using Microsoft.EntityFrameworkCore;
using MovieReservation.Application.Interfaces.Persistence;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Infrastructure.Persistence.Repositories;

internal sealed class ShowtimeRepository(AppDbContext dbContext) : IShowtimeRepository
{
  public Task<Showtime?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
      dbContext.Showtimes.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

  public Task<Showtime?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default) =>
      dbContext.Showtimes
          .Include(s => s.Movie)
          .Include(s => s.Hall)
          .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

  public async Task<IReadOnlyList<Showtime>> GetUpcomingAsync(
      int? movieId = null,
      int? hallId = null,
      CancellationToken cancellationToken = default)
  {
    var nowUtc = DateTimeOffset.UtcNow;
    var query = dbContext.Showtimes
        .AsNoTracking()
        .Include(s => s.Movie)
        .Include(s => s.Hall)
        .Where(s => s.StartTime > nowUtc);

    if (movieId.HasValue)
    {
      query = query.Where(s => s.MovieId == movieId.Value);
    }

    if (hallId.HasValue)
    {
      query = query.Where(s => s.HallId == hallId.Value);
    }

    return await query
        .OrderBy(s => s.StartTime)
        .ToListAsync(cancellationToken);
  }

  public Task<bool> HasOverlappingShowtimeAsync(
      int hallId,
      DateTimeOffset startTime,
      DateTimeOffset endTime,
      int? excludeShowtimeId = null,
      CancellationToken cancellationToken = default)
  {
    var query = dbContext.Showtimes
        .Where(s => s.HallId == hallId && s.StartTime < endTime && s.EndTime > startTime);

    if (excludeShowtimeId.HasValue)
    {
      query = query.Where(s => s.Id != excludeShowtimeId.Value);
    }

    return query.AnyAsync(cancellationToken);
  }

  public async Task AddAsync(Showtime showtime, CancellationToken cancellationToken = default) =>
      await dbContext.Showtimes.AddAsync(showtime, cancellationToken);
}
