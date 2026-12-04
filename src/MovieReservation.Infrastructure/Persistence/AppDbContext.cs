using Microsoft.EntityFrameworkCore;
using MovieReservation.Application.Interfaces.Persistence;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork
{
  public DbSet<Movie> Movies => Set<Movie>();

  public DbSet<Hall> Halls => Set<Hall>();

  public DbSet<Seat> Seats => Set<Seat>();

  public DbSet<Showtime> Showtimes => Set<Showtime>();

  public DbSet<Reservation> Reservations => Set<Reservation>();

  public DbSet<ReservationSeat> ReservationSeats => Set<ReservationSeat>();

  public DbSet<User> Users => Set<User>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);
    modelBuilder.HasPostgresExtension("btree_gist");
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
  }
}
