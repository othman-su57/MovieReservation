using MovieReservation.Domain.Entities;

namespace MovieReservation.Application.Interfaces.Persistence;

public interface IReservationRepository
{
  Task<Reservation?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

  Task<Reservation?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<Reservation>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);

  Task<IReadOnlySet<int>> GetActiveReservedSeatIdsAsync(int showtimeId, CancellationToken cancellationToken = default);

  Task<bool> AnyActiveSeatsReservedAsync(
      int showtimeId,
      IReadOnlyCollection<int> seatIds,
      CancellationToken cancellationToken = default);

  Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default);
}
