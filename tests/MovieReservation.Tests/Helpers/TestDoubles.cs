using MovieReservation.Application.Interfaces.Persistence;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Tests.Helpers;

internal static class TestEntityExtensions
{
  public static T WithId<T>(this T entity, int id) where T : class
  {
    typeof(T).GetProperty("Id")!.SetValue(entity, id);
    return entity;
  }

  public static void SetNavigation<T>(this T entity, string propertyName, object value) where T : class
  {
    typeof(T).GetProperty(propertyName)!.SetValue(entity, value);
  }
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
  public int SaveCount { get; private set; }

  public bool ThrowOnSave { get; set; }

  public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
  {
    if (ThrowOnSave)
    {
      throw new InvalidOperationException("Simulated persistence failure.");
    }

    SaveCount++;
    return Task.FromResult(1);
  }
}

internal sealed class InMemoryUserRepository : IUserRepository
{
  private readonly List<User> _users = [];

  public void Seed(params User[] users) => _users.AddRange(users);

  public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
      Task.FromResult(_users.FirstOrDefault(u => u.Id == id));

  public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
      Task.FromResult(_users.FirstOrDefault(u => u.Email == email));

  public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default) =>
      Task.FromResult(_users.Any(u => u.Email == email));

  public Task AddAsync(User user, CancellationToken cancellationToken = default)
  {
    if (user.Id == 0)
    {
      user.WithId(_users.Count + 1);
    }

    _users.Add(user);
    return Task.CompletedTask;
  }
}

internal sealed class InMemoryMovieRepository : IMovieRepository
{
  private readonly List<Movie> _movies = [];

  public void Seed(params Movie[] movies) => _movies.AddRange(movies);

  public Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
      Task.FromResult(_movies.FirstOrDefault(m => m.Id == id));

  public Task<IReadOnlyList<Movie>> GetAllAsync(string? genre = null, CancellationToken cancellationToken = default)
  {
    IEnumerable<Movie> query = _movies;
    if (!string.IsNullOrWhiteSpace(genre))
    {
      query = query.Where(m => m.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase));
    }

    return Task.FromResult<IReadOnlyList<Movie>>(query.ToList());
  }

  public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) =>
      Task.FromResult(_movies.Any(m => m.Id == id));

  public Task AddAsync(Movie movie, CancellationToken cancellationToken = default)
  {
    if (movie.Id == 0)
    {
      movie.WithId(_movies.Count + 1);
    }

    _movies.Add(movie);
    return Task.CompletedTask;
  }

  public void Remove(Movie movie) => _movies.Remove(movie);
}

internal sealed class InMemoryHallRepository : IHallRepository
{
  private readonly List<Hall> _halls = [];

  public IReadOnlyList<Hall> Halls => _halls;

  public void Seed(params Hall[] halls) => _halls.AddRange(halls);

  public Task<Hall?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
      Task.FromResult(_halls.FirstOrDefault(h => h.Id == id));

  public Task<Hall?> GetByIdWithSeatsAsync(int id, CancellationToken cancellationToken = default) =>
      Task.FromResult(_halls.FirstOrDefault(h => h.Id == id));

  public Task<IReadOnlyList<Hall>> GetAllWithSeatsAsync(CancellationToken cancellationToken = default) =>
      Task.FromResult<IReadOnlyList<Hall>>(_halls.ToList());

  public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) =>
      Task.FromResult(_halls.Any(h => h.Id == id));

  public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default) =>
      Task.FromResult(_halls.Any(h => h.Name.Equals(name, StringComparison.OrdinalIgnoreCase)));

  public Task<IReadOnlyList<Seat>> GetSeatsByIdsAsync(
      int hallId,
      IReadOnlyCollection<int> seatIds,
      CancellationToken cancellationToken = default)
  {
    var seats = _halls
        .Where(h => h.Id == hallId)
        .SelectMany(h => h.Seats)
        .Where(s => seatIds.Contains(s.Id))
        .ToList();

    return Task.FromResult<IReadOnlyList<Seat>>(seats);
  }

  public Task AddAsync(Hall hall, CancellationToken cancellationToken = default)
  {
    if (hall.Id == 0)
    {
      hall.WithId(_halls.Count + 1);
    }

    _halls.Add(hall);
    return Task.CompletedTask;
  }
}

internal sealed class InMemoryShowtimeRepository : IShowtimeRepository
{
  private readonly List<Showtime> _showtimes = [];

  public IReadOnlyList<Showtime> Showtimes => _showtimes;

  public void Seed(params Showtime[] showtimes) => _showtimes.AddRange(showtimes);

  public Task<Showtime?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
      Task.FromResult(_showtimes.FirstOrDefault(s => s.Id == id));

  public Task<Showtime?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default) =>
      Task.FromResult(_showtimes.FirstOrDefault(s => s.Id == id));

  public Task<IReadOnlyList<Showtime>> GetUpcomingAsync(
      int? movieId = null,
      int? hallId = null,
      CancellationToken cancellationToken = default)
  {
    var now = DateTimeOffset.UtcNow;
    IEnumerable<Showtime> query = _showtimes.Where(s => s.StartTime > now);

    if (movieId.HasValue)
    {
      query = query.Where(s => s.MovieId == movieId.Value);
    }

    if (hallId.HasValue)
    {
      query = query.Where(s => s.HallId == hallId.Value);
    }

    return Task.FromResult<IReadOnlyList<Showtime>>(query.OrderBy(s => s.StartTime).ToList());
  }

  public Task<bool> HasOverlappingShowtimeAsync(
      int hallId,
      DateTimeOffset startTime,
      DateTimeOffset endTime,
      int? excludeShowtimeId = null,
      CancellationToken cancellationToken = default)
  {
    var overlaps = _showtimes.Any(s =>
        s.HallId == hallId
        && s.StartTime < endTime
        && s.EndTime > startTime
        && (!excludeShowtimeId.HasValue || s.Id != excludeShowtimeId.Value));

    return Task.FromResult(overlaps);
  }

  public Task AddAsync(Showtime showtime, CancellationToken cancellationToken = default)
  {
    if (showtime.Id == 0)
    {
      showtime.WithId(_showtimes.Count + 1);
    }

    _showtimes.Add(showtime);
    return Task.CompletedTask;
  }
}

internal sealed class InMemoryReservationRepository : IReservationRepository
{
  private readonly List<Reservation> _reservations = [];

  public IReadOnlyList<Reservation> Reservations => _reservations;

  public void Seed(params Reservation[] reservations) => _reservations.AddRange(reservations);

  public Task<Reservation?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
      Task.FromResult(_reservations.FirstOrDefault(r => r.Id == id));

  public Task<Reservation?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default) =>
      Task.FromResult(_reservations.FirstOrDefault(r => r.Id == id));

  public Task<IReadOnlyList<Reservation>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default) =>
      Task.FromResult<IReadOnlyList<Reservation>>(
          _reservations.Where(r => r.UserId == userId).OrderByDescending(r => r.CreatedAt).ToList());

  public Task<IReadOnlySet<int>> GetActiveReservedSeatIdsAsync(
      int showtimeId,
      CancellationToken cancellationToken = default)
  {
    var set = _reservations
        .SelectMany(r => r.ReservationSeats)
        .Where(rs => rs.ShowtimeId == showtimeId && rs.IsActive)
        .Select(rs => rs.SeatId)
        .ToHashSet();

    return Task.FromResult<IReadOnlySet<int>>(set);
  }

  public Task<bool> AnyActiveSeatsReservedAsync(
      int showtimeId,
      IReadOnlyCollection<int> seatIds,
      CancellationToken cancellationToken = default)
  {
    var any = _reservations
        .SelectMany(r => r.ReservationSeats)
        .Any(rs => rs.ShowtimeId == showtimeId && rs.IsActive && seatIds.Contains(rs.SeatId));

    return Task.FromResult(any);
  }

  public Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
  {
    if (reservation.Id == 0)
    {
      reservation.WithId(_reservations.Count + 1);
    }

    _reservations.Add(reservation);
    return Task.CompletedTask;
  }
}
