namespace MovieReservation.Application.DTOs.Movies;

public sealed record CreateMovieRequest(
    string Title,
    string Description,
    int DurationMinutes,
    string Genre,
    string? PosterUrl = null);

public sealed record MovieResponse(
    int Id,
    string Title,
    string Description,
    int DurationMinutes,
    string Genre,
    string? PosterUrl);
