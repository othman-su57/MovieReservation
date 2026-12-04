using MovieReservation.Domain.Entities;

namespace MovieReservation.Application.Interfaces.Persistence;

public interface IShowtimeRepository
{
  Task<Showtime?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

  Task<Showtime?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<Showtime>> GetUpcomingAsync(int? movieId = null, int? hallId = null, CancellationToken cancellationToken = default);

  Task<bool> HasOverlappingShowtimeAsync(
      int hallId,
      DateTimeOffset startTime,
      DateTimeOffset endTime,
      int? excludeShowtimeId = null,
      CancellationToken cancellationToken = default);

  Task AddAsync(Showtime showtime, CancellationToken cancellationToken = default);
}
