namespace MovieReservation.Domain.Entities;

public class Hall
{
  public int Id { get; set; }

  public string Name { get; set; } = string.Empty;

  // Navigation Properties
  public ICollection<Seat> Seats { get; set; }
      = new HashSet<Seat>();

  public ICollection<Showtime> Showtimes { get; set; }
      = new HashSet<Showtime>();
}
