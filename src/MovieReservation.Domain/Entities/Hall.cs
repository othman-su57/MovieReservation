namespace MovieReservation.Domain.Entities;

public class Hall
{
  public int Id { get; private set; }

  public string Name { get; private set; } = string.Empty;

  // Navigation Properties
  private readonly HashSet<Seat> _seats = new();
  public IReadOnlyCollection<Seat> Seats => _seats;

  private readonly HashSet<Showtime> _showtimes = new();
  public IReadOnlyCollection<Showtime> Showtimes => _showtimes;

  private Hall() { }

  public Hall(string name)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(name);

    Name = name;
  }
}
