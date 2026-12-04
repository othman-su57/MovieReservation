using MovieReservation.Domain.Entities;

namespace MovieReservation.Application.Interfaces.Persistence;

public interface IHallRepository
{
  Task<Hall?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

  Task<Hall?> GetByIdWithSeatsAsync(int id, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<Hall>> GetAllWithSeatsAsync(CancellationToken cancellationToken = default);

  Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

  Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<Seat>> GetSeatsByIdsAsync(int hallId, IReadOnlyCollection<int> seatIds, CancellationToken cancellationToken = default);

  Task AddAsync(Hall hall, CancellationToken cancellationToken = default);

  Task AddSeatsAsync(IEnumerable<Seat> seats, CancellationToken cancellationToken = default);
}
