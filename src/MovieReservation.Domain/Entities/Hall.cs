using MovieReservation.Domain.Enums;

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

  public Seat AddSeat(string row, int number, SeatTier tier, decimal priceMultiplier)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(row);

    var normalizedRow = row.Trim().ToUpperInvariant();
    if (_seats.Any(s => s.Row == normalizedRow && s.Number == number))
    {
      throw new InvalidOperationException($"Seat '{normalizedRow}{number}' already exists in this hall.");
    }

    var seat = new Seat(this, normalizedRow, number, tier, priceMultiplier);
    _seats.Add(seat);
    return seat;
  }
}
