using Microsoft.EntityFrameworkCore;
using MovieReservation.Application.Interfaces.Persistence;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Infrastructure.Persistence.Repositories;

internal sealed class MovieRepository(AppDbContext dbContext) : IMovieRepository
{
  public Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
      dbContext.Movies.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

  public async Task<IReadOnlyList<Movie>> GetAllAsync(string? genre = null, CancellationToken cancellationToken = default)
  {
    var query = dbContext.Movies.AsNoTracking();

    if (!string.IsNullOrWhiteSpace(genre))
    {
      var normalizedGenre = genre.Trim().ToLower();
      query = query.Where(m => m.Genre.ToLower() == normalizedGenre);
    }

    return await query
        .OrderBy(m => m.Title)
        .ToListAsync(cancellationToken);
  }

  public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) =>
      dbContext.Movies.AnyAsync(m => m.Id == id, cancellationToken);

  public async Task AddAsync(Movie movie, CancellationToken cancellationToken = default) =>
      await dbContext.Movies.AddAsync(movie, cancellationToken);

  public void Remove(Movie movie) =>
      dbContext.Movies.Remove(movie);
}
