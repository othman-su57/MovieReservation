using Microsoft.EntityFrameworkCore;
using MovieReservation.Application.Interfaces.Persistence;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Infrastructure.Persistence.Repositories;

internal sealed class ReservationRepository(AppDbContext dbContext) : IReservationRepository
{
  public Task<Reservation?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
      dbContext.Reservations.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

  public Task<Reservation?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default) =>
      dbContext.Reservations
          .Include(r => r.Showtime)
              .ThenInclude(s => s.Movie)
          .Include(r => r.Showtime)
              .ThenInclude(s => s.Hall)
          .Include(r => r.ReservationSeats)
              .ThenInclude(rs => rs.Seat)
          .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

  public async Task<IReadOnlyList<Reservation>> GetByUserIdAsync(
      int userId,
      CancellationToken cancellationToken = default) =>
      await dbContext.Reservations
          .AsNoTracking()
          .Include(r => r.Showtime)
              .ThenInclude(s => s.Movie)
          .Include(r => r.Showtime)
              .ThenInclude(s => s.Hall)
          .Include(r => r.ReservationSeats)
              .ThenInclude(rs => rs.Seat)
          .Where(r => r.UserId == userId)
          .OrderByDescending(r => r.CreatedAt)
          .ToListAsync(cancellationToken);

  public async Task<IReadOnlySet<int>> GetActiveReservedSeatIdsAsync(
      int showtimeId,
      CancellationToken cancellationToken = default)
  {
    var seatIds = await dbContext.ReservationSeats
        .AsNoTracking()
        .Where(rs => rs.ShowtimeId == showtimeId && rs.IsActive)
        .Select(rs => rs.SeatId)
        .ToListAsync(cancellationToken);

    return seatIds.ToHashSet();
  }

  public Task<bool> AnyActiveSeatsReservedAsync(
      int showtimeId,
      IReadOnlyCollection<int> seatIds,
      CancellationToken cancellationToken = default)
  {
    if (seatIds.Count == 0)
    {
      return Task.FromResult(false);
    }

    return dbContext.ReservationSeats.AnyAsync(
        rs => rs.ShowtimeId == showtimeId && rs.IsActive && seatIds.Contains(rs.SeatId),
        cancellationToken);
  }

  public async Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default) =>
      await dbContext.Reservations.AddAsync(reservation, cancellationToken);
}
