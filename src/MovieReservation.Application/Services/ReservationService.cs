using MovieReservation.Application.Common.Exceptions;
using MovieReservation.Application.Common.Helpers;
using MovieReservation.Application.DTOs.Reservations;
using MovieReservation.Application.Interfaces.Persistence;
using MovieReservation.Application.Interfaces.Services;
using MovieReservation.Domain.Entities;
using MovieReservation.Domain.Enums;

namespace MovieReservation.Application.Services;

public sealed class ReservationService(
    IReservationRepository reservationRepository,
    IShowtimeRepository showtimeRepository,
    IHallRepository hallRepository,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : IReservationService
{
  public async Task<ReservationResponse> CreateReservationAsync(
      int userId,
      CreateReservationRequest request,
      CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(request);

    if (userId <= 0)
    {
      throw new ValidationException("Invalid user id.");
    }

    if (request.SeatIds is null || request.SeatIds.Count == 0)
    {
      throw new ValidationException("At least one seat must be selected.");
    }

    var distinctSeatIds = request.SeatIds.Distinct().ToArray();
    if (distinctSeatIds.Length != request.SeatIds.Count)
    {
      throw new ValidationException("Duplicate seat ids are not allowed.");
    }

    if (distinctSeatIds.Any(id => id <= 0))
    {
      throw new ValidationException("All seat ids must be positive integers.");
    }

    _ = await userRepository.GetByIdAsync(userId, cancellationToken)
        ?? throw new NotFoundException($"User with id {userId} was not found.");

    var showtime = await showtimeRepository.GetByIdWithDetailsAsync(request.ShowtimeId, cancellationToken)
        ?? throw new NotFoundException($"Showtime with id {request.ShowtimeId} was not found.");

    if (showtime.StartTime <= DateTimeOffset.UtcNow)
    {
      throw new ConflictException("Cannot reserve seats for a showtime that has already started.");
    }

    var seats = await hallRepository.GetSeatsByIdsAsync(showtime.HallId, distinctSeatIds, cancellationToken);
    if (seats.Count != distinctSeatIds.Length)
    {
      throw new ValidationException("One or more selected seats do not exist in the showtime's hall.");
    }

    if (await reservationRepository.AnyActiveSeatsReservedAsync(showtime.Id, distinctSeatIds, cancellationToken))
    {
      throw new ConflictException("One or more selected seats are already reserved for this showtime.");
    }

    var reservation = new Reservation(userId, showtime.Id);
    foreach (var seat in seats)
    {
      var pricePaid = SeatPricing.CalculatePrice(showtime.BasePrice, seat.PriceMultiplier);
      reservation.AddSeat(seat.Id, pricePaid);
    }

    await reservationRepository.AddAsync(reservation, cancellationToken);
    await unitOfWork.SaveChangesAsync(cancellationToken);

    var seatsById = seats.ToDictionary(s => s.Id);
    return MapToResponse(reservation, showtime, seatsById);
  }

  public async Task<ReservationResponse> GetReservationByIdAsync(
      int reservationId,
      int requestingUserId,
      bool isAdmin,
      CancellationToken cancellationToken = default)
  {
    var reservation = await reservationRepository.GetByIdWithDetailsAsync(reservationId, cancellationToken)
        ?? throw new NotFoundException($"Reservation with id {reservationId} was not found.");

    if (!isAdmin && reservation.UserId != requestingUserId)
    {
      throw new ForbiddenException("You are not allowed to access this reservation.");
    }

    return MapToResponse(reservation);
  }

  public async Task<IReadOnlyList<ReservationResponse>> GetUserReservationsAsync(
      int userId,
      CancellationToken cancellationToken = default)
  {
    var reservations = await reservationRepository.GetByUserIdAsync(userId, cancellationToken);
    return reservations.Select(MapToResponse).ToList();
  }

  public async Task CancelReservationAsync(
      int reservationId,
      int requestingUserId,
      bool isAdmin,
      CancellationToken cancellationToken = default)
  {
    var reservation = await reservationRepository.GetByIdWithDetailsAsync(reservationId, cancellationToken)
        ?? throw new NotFoundException($"Reservation with id {reservationId} was not found.");

    if (!isAdmin && reservation.UserId != requestingUserId)
    {
      throw new ForbiddenException("You are not allowed to cancel this reservation.");
    }

    if (reservation.Status == ReservationStatus.Cancelled)
    {
      throw new ConflictException("Reservation is already cancelled.");
    }

    if (reservation.Showtime.StartTime <= DateTimeOffset.UtcNow)
    {
      throw new ConflictException("Cannot cancel a reservation after the showtime has started.");
    }

    reservation.Cancel();
    await unitOfWork.SaveChangesAsync(cancellationToken);
  }

  private static ReservationResponse MapToResponse(Reservation reservation)
  {
    var seatsById = reservation.ReservationSeats.ToDictionary(rs => rs.SeatId, rs => rs.Seat);
    return MapToResponse(reservation, reservation.Showtime, seatsById);
  }

  private static ReservationResponse MapToResponse(
      Reservation reservation,
      Showtime showtime,
      IReadOnlyDictionary<int, Seat> seatsById)
  {
    var seatResponses = reservation.ReservationSeats
        .Select(rs =>
        {
          var seat = seatsById[rs.SeatId];
          return new ReservationSeatResponse(
              rs.SeatId,
              seat.Row,
              seat.Number,
              seat.Tier,
              rs.PricePaid,
              rs.IsActive);
        })
        .OrderBy(s => s.Row)
        .ThenBy(s => s.Number)
        .ToList();

    var totalPrice = seatResponses.Sum(s => s.PricePaid);

    return new ReservationResponse(
        reservation.Id,
        reservation.UserId,
        reservation.ShowtimeId,
        showtime.Movie.Title,
        showtime.Hall.Name,
        showtime.StartTime,
        reservation.Status,
        totalPrice,
        reservation.CreatedAt,
        seatResponses);
  }
}
