namespace MovieReservation.Domain.Entities;

public class Movie
{
  public int Id { get; set; }

  public string Title { get; set; } = string.Empty;

  public string Description { get; set; } = string.Empty;

  public int DurationMinutes { get; set; }

  public string Genre { get; set; } = string.Empty;

  public string? PosterUrl { get; set; }

  // Navigation Properties
  public ICollection<Showtime> Showtimes { get; set; }
      = new HashSet<Showtime>();
}
