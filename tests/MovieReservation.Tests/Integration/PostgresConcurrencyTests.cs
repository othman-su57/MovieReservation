using Microsoft.EntityFrameworkCore;
using MovieReservation.Application.Common.Exceptions;
using MovieReservation.Application.DTOs.Reservations;
using MovieReservation.Application.DTOs.Showtimes;
using MovieReservation.Application.Services;
using MovieReservation.Domain.Entities;
using MovieReservation.Domain.Enums;
using MovieReservation.Infrastructure.Persistence;
using MovieReservation.Infrastructure.Persistence.Repositories;
using Npgsql;

namespace MovieReservation.Tests.Integration;

public sealed class PostgresConcurrencyTests : IAsyncLifetime
{
  private readonly string _databaseName = $"movie_reservation_test_{Guid.NewGuid():N}";
  private string _connectionString = string.Empty;

  public async Task InitializeAsync()
  {
    var baseConnStr = Environment.GetEnvironmentVariable("TEST_POSTGRES_CONNECTION")
        ?? "Host=localhost;Port=5432;Username=postgres";

    var adminBuilder = new NpgsqlConnectionStringBuilder(baseConnStr)
    {
      Database = "postgres"
    };

    await using (var adminConnection = new NpgsqlConnection(adminBuilder.ConnectionString))
    {
      await adminConnection.OpenAsync();
      await using var createDbCmd = new NpgsqlCommand($"CREATE DATABASE \"{_databaseName}\";", adminConnection);
      await createDbCmd.ExecuteNonQueryAsync();
    }

    var testBuilder = new NpgsqlConnectionStringBuilder(baseConnStr)
    {
      Database = _databaseName
    };
    _connectionString = testBuilder.ConnectionString;

    await using var dbContext = CreateDbContext();
    await dbContext.Database.MigrateAsync();
  }

  public async Task DisposeAsync()
  {
    NpgsqlConnection.ClearAllPools();

    var builder = new NpgsqlConnectionStringBuilder(_connectionString);
    var dbName = builder.Database;
    builder.Database = "postgres";

    await using var adminConnection = new NpgsqlConnection(builder.ConnectionString);
    await adminConnection.OpenAsync();

    // Terminate active connections before dropping the ephemeral test database.
    await using var terminateCmd = new NpgsqlCommand(
        $"""
        SELECT pg_terminate_backend(pid)
        FROM pg_stat_activity
        WHERE datname = '{dbName}' AND pid <> pg_backend_pid();
        """,
        adminConnection);

    await terminateCmd.ExecuteNonQueryAsync();

    await using var dropCmd = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{dbName}\";", adminConnection);
    await dropCmd.ExecuteNonQueryAsync();
  }

  private AppDbContext CreateDbContext()
  {
    var options = new DbContextOptionsBuilder<AppDbContext>()
        .UseNpgsql(_connectionString)
        .Options;

    return new AppDbContext(options);
  }

  private async Task<(int User1Id, int User2Id, int MovieId, int HallId, int SeatId, int ShowtimeId)> SeedBaseDataAsync()
  {
    await using var db = CreateDbContext();

    var user1 = new User("User One", "u1@example.com", "hash1", UserRole.Customer);
    var user2 = new User("User Two", "u2@example.com", "hash2", UserRole.Customer);
    var movie = new Movie("Interstellar", "Space", 169, "Sci-Fi");
    var hall = new Hall("Main Hall");
    var seat = hall.AddSeat("A", 1, SeatTier.VIP, 1.5m);

    db.Users.AddRange(user1, user2);
    db.Movies.Add(movie);
    db.Halls.Add(hall);
    await db.SaveChangesAsync();

    var start = DateTimeOffset.UtcNow.AddDays(2);
    var showtime = new Showtime(movie.Id, hall.Id, start, start.AddMinutes(movie.DurationMinutes), 10m);
    db.Showtimes.Add(showtime);
    await db.SaveChangesAsync();

    return (user1.Id, user2.Id, movie.Id, hall.Id, seat.Id, showtime.Id);
  }

  [Fact]
  public async Task ConcurrentSeatReservations_OnlyOneSucceeds_SecondRejectedByConstraintOrPreCheck()
  {
    var seed = await SeedBaseDataAsync();

    var readyCount = 0;
    var bothReady = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

    async Task<Exception?> AttemptReservationAsync(int userId)
    {
      await using var db = CreateDbContext();
      var service = new ReservationService(
          new ReservationRepository(db),
          new ShowtimeRepository(db),
          new HallRepository(db),
          new UserRepository(db),
          db);

      if (Interlocked.Increment(ref readyCount) == 2)
      {
        bothReady.TrySetResult();
      }

      await bothReady.Task;

      try
      {
        await service.CreateReservationAsync(userId, new CreateReservationRequest(seed.ShowtimeId, [seed.SeatId]));
        return null;
      }
      catch (Exception ex)
      {
        return ex;
      }
    }

    var results = await Task.WhenAll(
        Task.Run(() => AttemptReservationAsync(seed.User1Id)),
        Task.Run(() => AttemptReservationAsync(seed.User2Id)));

    Assert.Equal(1, results.Count(r => r is null));
    var failure = Assert.Single(results, r => r is not null)!;
    Assert.True(
        failure is ConflictException
        || (failure is DbUpdateException dbEx && dbEx.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation }),
        $"Unexpected exception type: {failure}");

    await using var verifyDb = CreateDbContext();
    var activeCount = await verifyDb.ReservationSeats
        .CountAsync(rs => rs.ShowtimeId == seed.ShowtimeId && rs.SeatId == seed.SeatId && rs.IsActive);

    Assert.Equal(1, activeCount);
  }

  [Fact]
  public async Task ConcurrentOverlappingShowtimes_BlockedByPostgresExclusionConstraint()
  {
    await using var setupDb = CreateDbContext();
    var movie = new Movie("Dune", "Desert", 120, "Sci-Fi");
    var hall = new Hall("Concurrent Hall");
    setupDb.Movies.Add(movie);
    setupDb.Halls.Add(hall);
    await setupDb.SaveChangesAsync();

    var start1 = DateTimeOffset.UtcNow.AddDays(3);
    var start2 = start1.AddMinutes(30); // Overlaps with [start1, start1 + 120m)

    var readyCount = 0;
    var bothReady = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

    // Bypass pre-check and test concurrent INSERTs directly against PostgreSQL EXCLUDE USING gist
    async Task<Exception?> InsertShowtimeDirectlyAsync(DateTimeOffset start)
    {
      await using var db = CreateDbContext();
      db.Showtimes.Add(new Showtime(movie.Id, hall.Id, start, start.AddMinutes(120), 12m));

      if (Interlocked.Increment(ref readyCount) == 2)
      {
        bothReady.TrySetResult();
      }

      await bothReady.Task;

      try
      {
        await db.SaveChangesAsync();
        return null;
      }
      catch (Exception ex)
      {
        return ex;
      }
    }

    var results = await Task.WhenAll(
        Task.Run(() => InsertShowtimeDirectlyAsync(start1)),
        Task.Run(() => InsertShowtimeDirectlyAsync(start2)));

    Assert.Equal(1, results.Count(r => r is null));
    var failure = Assert.Single(results, r => r is not null)!;
    var dbUpdateEx = Assert.IsType<DbUpdateException>(failure);
    var pgEx = Assert.IsType<PostgresException>(dbUpdateEx.InnerException);
    Assert.Equal(PostgresErrorCodes.ExclusionViolation, pgEx.SqlState);
  }

  [Fact]
  public async Task AdjacentShowtimes_AndRebookingAfterCancellation_WorkEndToEndInPostgres()
  {
    var seed = await SeedBaseDataAsync();

    await using (var db = CreateDbContext())
    {
      var showtimeService = new ShowtimeService(
          new ShowtimeRepository(db),
          new MovieRepository(db),
          new HallRepository(db),
          new ReservationRepository(db),
          db);

      var existingShowtime = await db.Showtimes.FirstAsync(s => s.Id == seed.ShowtimeId);

      // Adjacent showtime starts exactly at existingShowtime.EndTime -> allowed by [) tstzrange
      var adjacent = await showtimeService.CreateShowtimeAsync(
          new CreateShowtimeRequest(seed.MovieId, seed.HallId, existingShowtime.EndTime, 14m));
      Assert.Equal(existingShowtime.EndTime, adjacent.StartTime);

      var reservationService = new ReservationService(
          new ReservationRepository(db),
          new ShowtimeRepository(db),
          new HallRepository(db),
          new UserRepository(db),
          db);

      var firstReservation = await reservationService.CreateReservationAsync(
          seed.User1Id,
          new CreateReservationRequest(seed.ShowtimeId, [seed.SeatId]));

      await reservationService.CancelReservationAsync(firstReservation.Id, seed.User1Id, isAdmin: false);

      // Because partial unique index only applies WHERE "IsActive" = true, user2 can rebook the same seat
      var secondReservation = await reservationService.CreateReservationAsync(
          seed.User2Id,
          new CreateReservationRequest(seed.ShowtimeId, [seed.SeatId]));

      Assert.Equal(ReservationStatus.Confirmed, secondReservation.Status);
    }
  }
}
