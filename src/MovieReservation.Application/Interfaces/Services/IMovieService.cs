using MovieReservation.Application.DTOs.Movies;

namespace MovieReservation.Application.Interfaces.Services;

public interface IMovieService
{
  Task<MovieResponse> CreateMovieAsync(CreateMovieRequest request, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<MovieResponse>> GetAllMoviesAsync(string? genre = null, CancellationToken cancellationToken = default);

  Task<MovieResponse> GetMovieByIdAsync(int id, CancellationToken cancellationToken = default);

  Task DeleteMovieAsync(int id, CancellationToken cancellationToken = default);
}
