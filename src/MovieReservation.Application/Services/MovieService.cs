using MovieReservation.Application.Common.Exceptions;
using MovieReservation.Application.DTOs.Movies;
using MovieReservation.Application.Interfaces.Persistence;
using MovieReservation.Application.Interfaces.Services;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Application.Services;

public sealed class MovieService(
    IMovieRepository movieRepository,
    IUnitOfWork unitOfWork) : IMovieService
{
  public async Task<MovieResponse> CreateMovieAsync(CreateMovieRequest request, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(request);

    if (string.IsNullOrWhiteSpace(request.Title))
    {
      throw new ValidationException("Movie title is required.");
    }

    if (request.DurationMinutes <= 0)
    {
      throw new ValidationException("Movie duration must be greater than zero.");
    }

    if (string.IsNullOrWhiteSpace(request.Genre))
    {
      throw new ValidationException("Movie genre is required.");
    }

    var movie = new Movie(
        request.Title.Trim(),
        request.Description?.Trim() ?? string.Empty,
        request.DurationMinutes,
        request.Genre.Trim(),
        string.IsNullOrWhiteSpace(request.PosterUrl) ? null : request.PosterUrl.Trim());

    await movieRepository.AddAsync(movie, cancellationToken);
    await unitOfWork.SaveChangesAsync(cancellationToken);

    return MapToResponse(movie);
  }

  public async Task<IReadOnlyList<MovieResponse>> GetAllMoviesAsync(string? genre = null, CancellationToken cancellationToken = default)
  {
    var movies = await movieRepository.GetAllAsync(genre?.Trim(), cancellationToken);
    return movies.Select(MapToResponse).ToList();
  }

  public async Task<MovieResponse> GetMovieByIdAsync(int id, CancellationToken cancellationToken = default)
  {
    var movie = await movieRepository.GetByIdAsync(id, cancellationToken)
        ?? throw new NotFoundException($"Movie with id {id} was not found.");

    return MapToResponse(movie);
  }

  public async Task DeleteMovieAsync(int id, CancellationToken cancellationToken = default)
  {
    var movie = await movieRepository.GetByIdAsync(id, cancellationToken)
        ?? throw new NotFoundException($"Movie with id {id} was not found.");

    movieRepository.Remove(movie);
    await unitOfWork.SaveChangesAsync(cancellationToken);
  }

  private static MovieResponse MapToResponse(Movie movie) =>
      new(movie.Id, movie.Title, movie.Description, movie.DurationMinutes, movie.Genre, movie.PosterUrl);
}
