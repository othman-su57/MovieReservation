using MovieReservation.Application.Common.Exceptions;
using MovieReservation.Application.DTOs.Halls;
using MovieReservation.Application.Interfaces.Persistence;
using MovieReservation.Application.Interfaces.Services;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Application.Services;

public sealed class HallService(
    IHallRepository hallRepository,
    IUnitOfWork unitOfWork) : IHallService
{
  public async Task<HallResponse> CreateHallAsync(CreateHallRequest request, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(request);

    if (string.IsNullOrWhiteSpace(request.Name))
    {
      throw new ValidationException("Hall name is required.");
    }

    if (request.Seats is null || request.Seats.Count == 0)
    {
      throw new ValidationException("A hall must have at least one seat.");
    }

    var seenSeatCoordinates = new HashSet<(string Row, int Number)>();
    foreach (var seatRequest in request.Seats)
    {
      if (string.IsNullOrWhiteSpace(seatRequest.Row))
      {
        throw new ValidationException("Seat row is required.");
      }

      if (seatRequest.Number <= 0)
      {
        throw new ValidationException("Seat number must be greater than zero.");
      }

      if (seatRequest.PriceMultiplier <= 0)
      {
        throw new ValidationException("Seat price multiplier must be greater than zero.");
      }

      var coordinate = (seatRequest.Row.Trim().ToUpperInvariant(), seatRequest.Number);
      if (!seenSeatCoordinates.Add(coordinate))
      {
        throw new ValidationException($"Duplicate seat '{coordinate.Item1}{coordinate.Number}' in request.");
      }
    }

    var hallName = request.Name.Trim();
    if (await hallRepository.ExistsByNameAsync(hallName, cancellationToken))
    {
      throw new ConflictException($"A hall named '{hallName}' already exists.");
    }

    var hall = new Hall(hallName);
    await hallRepository.AddAsync(hall, cancellationToken);
    await unitOfWork.SaveChangesAsync(cancellationToken);

    var seats = request.Seats
        .Select(s => new Seat(hall.Id, s.Row.Trim().ToUpperInvariant(), s.Number, s.Tier, s.PriceMultiplier))
        .ToList();

    await hallRepository.AddSeatsAsync(seats, cancellationToken);
    await unitOfWork.SaveChangesAsync(cancellationToken);

    return MapToResponse(hall, seats);
  }

  public async Task<IReadOnlyList<HallResponse>> GetAllHallsAsync(CancellationToken cancellationToken = default)
  {
    var halls = await hallRepository.GetAllWithSeatsAsync(cancellationToken);
    return halls.Select(h => MapToResponse(h, h.Seats)).ToList();
  }

  public async Task<HallResponse> GetHallByIdAsync(int id, CancellationToken cancellationToken = default)
  {
    var hall = await hallRepository.GetByIdWithSeatsAsync(id, cancellationToken)
        ?? throw new NotFoundException($"Hall with id {id} was not found.");

    return MapToResponse(hall, hall.Seats);
  }

  private static HallResponse MapToResponse(Hall hall, IEnumerable<Seat> seats)
  {
    var orderedSeats = seats
        .OrderBy(s => s.Row)
        .ThenBy(s => s.Number)
        .Select(s => new SeatResponse(s.Id, s.Row, s.Number, s.Tier, s.PriceMultiplier))
        .ToList();

    return new HallResponse(hall.Id, hall.Name, orderedSeats);
  }
}
