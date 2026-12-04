namespace MovieReservation.Domain.Entities;

public class Movie
{
  public int Id { get; private set; }

  public string Title { get; private set; } = string.Empty;

  public string Description { get; private set; } = string.Empty;

  public int DurationMinutes { get; private set; }

  public string Genre { get; private set; } = string.Empty;

  public string? PosterUrl { get; private set; }

  // Navigation Properties
  private readonly HashSet<Showtime> _showtimes = new();
  public IReadOnlyCollection<Showtime> Showtimes => _showtimes;

  private Movie() { }

  public Movie(
      string title,
      string description,
      int durationMinutes,
      string genre,
      string? posterUrl = null)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(title);
    ArgumentNullException.ThrowIfNull(description);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(durationMinutes);
    ArgumentException.ThrowIfNullOrWhiteSpace(genre);

    Title = title;
    Description = description;
    DurationMinutes = durationMinutes;
    Genre = genre;
    PosterUrl = posterUrl;
  }
}
