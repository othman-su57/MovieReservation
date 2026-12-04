using MovieReservation.Domain.Entities;

namespace MovieReservation.Application.Interfaces.Persistence;

public interface IMovieRepository
{
  Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<Movie>> GetAllAsync(string? genre = null, CancellationToken cancellationToken = default);

  Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

  Task AddAsync(Movie movie, CancellationToken cancellationToken = default);

  void Remove(Movie movie);
}
