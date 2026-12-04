using Microsoft.EntityFrameworkCore;
using MovieReservation.Application.Interfaces.Persistence;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Infrastructure.Persistence.Repositories;

internal sealed class HallRepository(AppDbContext dbContext) : IHallRepository
{
  public Task<Hall?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
      dbContext.Halls.FirstOrDefaultAsync(h => h.Id == id, cancellationToken);

  public Task<Hall?> GetByIdWithSeatsAsync(int id, CancellationToken cancellationToken = default) =>
      dbContext.Halls
          .Include(h => h.Seats)
          .FirstOrDefaultAsync(h => h.Id == id, cancellationToken);

  public async Task<IReadOnlyList<Hall>> GetAllWithSeatsAsync(CancellationToken cancellationToken = default) =>
      await dbContext.Halls
          .AsNoTracking()
          .Include(h => h.Seats)
          .OrderBy(h => h.Name)
          .ToListAsync(cancellationToken);

  public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) =>
      dbContext.Halls.AnyAsync(h => h.Id == id, cancellationToken);

  public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
  {
    var normalizedName = name.Trim().ToLower();
    return dbContext.Halls.AnyAsync(h => h.Name.ToLower() == normalizedName, cancellationToken);
  }

  public async Task<IReadOnlyList<Seat>> GetSeatsByIdsAsync(
      int hallId,
      IReadOnlyCollection<int> seatIds,
      CancellationToken cancellationToken = default)
  {
    if (seatIds.Count == 0)
    {
      return Array.Empty<Seat>();
    }

    return await dbContext.Seats
        .Where(s => s.HallId == hallId && seatIds.Contains(s.Id))
        .ToListAsync(cancellationToken);
  }

  public async Task AddAsync(Hall hall, CancellationToken cancellationToken = default) =>
      await dbContext.Halls.AddAsync(hall, cancellationToken);

  public Task AddSeatsAsync(IEnumerable<Seat> seats, CancellationToken cancellationToken = default) =>
      dbContext.Seats.AddRangeAsync(seats, cancellationToken);
}
