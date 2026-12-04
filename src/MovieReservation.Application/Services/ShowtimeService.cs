using MovieReservation.Application.Common.Exceptions;
using MovieReservation.Application.Common.Helpers;
using MovieReservation.Application.DTOs.Showtimes;
using MovieReservation.Application.Interfaces.Persistence;
using MovieReservation.Application.Interfaces.Services;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Application.Services;

public sealed class ShowtimeService(
    IShowtimeRepository showtimeRepository,
    IMovieRepository movieRepository,
    IHallRepository hallRepository,
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork) : IShowtimeService
{
  public async Task<ShowtimeResponse> CreateShowtimeAsync(CreateShowtimeRequest request, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(request);

    if (request.BasePrice < 0)
    {
      throw new ValidationException("Base price cannot be negative.");
    }

    var startTimeUtc = request.StartTime.ToUniversalTime();
    if (startTimeUtc <= DateTimeOffset.UtcNow)
    {
      throw new ValidationException("Showtime start time must be in the future.");
    }

    var movie = await movieRepository.GetByIdAsync(request.MovieId, cancellationToken)
        ?? throw new NotFoundException($"Movie with id {request.MovieId} was not found.");

    var hall = await hallRepository.GetByIdAsync(request.HallId, cancellationToken)
        ?? throw new NotFoundException($"Hall with id {request.HallId} was not found.");

    var endTimeUtc = startTimeUtc.AddMinutes(movie.DurationMinutes);
    var hasOverlap = await showtimeRepository.HasOverlappingShowtimeAsync(
        hall.Id,
        startTimeUtc,
        endTimeUtc,
        excludeShowtimeId: null,
        cancellationToken);

    if (hasOverlap)
    {
      throw new ConflictException($"Hall '{hall.Name}' already has an overlapping showtime during this time slot.");
    }

    var showtime = new Showtime(movie.Id, hall.Id, startTimeUtc, endTimeUtc, request.BasePrice);
    await showtimeRepository.AddAsync(showtime, cancellationToken);
    await unitOfWork.SaveChangesAsync(cancellationToken);

    return new ShowtimeResponse(
        showtime.Id,
        movie.Id,
        movie.Title,
        hall.Id,
        hall.Name,
        showtime.StartTime,
        showtime.EndTime,
        showtime.BasePrice);
  }

  public async Task<IReadOnlyList<ShowtimeResponse>> GetUpcomingShowtimesAsync(
      int? movieId = null,
      int? hallId = null,
      CancellationToken cancellationToken = default)
  {
    var showtimes = await showtimeRepository.GetUpcomingAsync(movieId, hallId, cancellationToken);

    return showtimes
        .Select(s => new ShowtimeResponse(
            s.Id,
            s.MovieId,
            s.Movie.Title,
            s.HallId,
            s.Hall.Name,
            s.StartTime,
            s.EndTime,
            s.BasePrice))
        .ToList();
  }

  public async Task<ShowtimeSeatMapResponse> GetShowtimeSeatMapAsync(int showtimeId, CancellationToken cancellationToken = default)
  {
    var showtime = await showtimeRepository.GetByIdWithDetailsAsync(showtimeId, cancellationToken)
        ?? throw new NotFoundException($"Showtime with id {showtimeId} was not found.");

    var hall = await hallRepository.GetByIdWithSeatsAsync(showtime.HallId, cancellationToken)
        ?? throw new NotFoundException($"Hall with id {showtime.HallId} was not found.");

    var activeReservedSeatIds = await reservationRepository.GetActiveReservedSeatIdsAsync(showtimeId, cancellationToken);

    var seatStatuses = hall.Seats
        .OrderBy(s => s.Row)
        .ThenBy(s => s.Number)
        .Select(seat => new ShowtimeSeatStatusResponse(
            seat.Id,
            seat.Row,
            seat.Number,
            seat.Tier,
            seat.PriceMultiplier,
            SeatPricing.CalculatePrice(showtime.BasePrice, seat.PriceMultiplier),
            IsAvailable: !activeReservedSeatIds.Contains(seat.Id)))
        .ToList();

    return new ShowtimeSeatMapResponse(
        showtime.Id,
        showtime.MovieId,
        showtime.Movie.Title,
        showtime.HallId,
        hall.Name,
        showtime.StartTime,
        showtime.EndTime,
        showtime.BasePrice,
        seatStatuses);
  }
}
