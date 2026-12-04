using MovieReservation.Domain.Enums;

namespace MovieReservation.Domain.Entities;

public class Seat
{
  public int Id { get; private set; }

  public int HallId { get; private set; }

  public string Row { get; private set; } = string.Empty;

  public int Number { get; private set; }

  public SeatTier Tier { get; private set; }

  public decimal PriceMultiplier { get; private set; }

  // Navigation Properties
  public Hall Hall { get; private set; } = null!;

  private readonly HashSet<ReservationSeat> _reservationSeats = new();
  public IReadOnlyCollection<ReservationSeat> ReservationSeats => _reservationSeats;

  private Seat() { }

  internal Seat(
      Hall hall,
      string row,
      int number,
      SeatTier tier,
      decimal priceMultiplier)
  {
    ArgumentNullException.ThrowIfNull(hall);
    ArgumentException.ThrowIfNullOrWhiteSpace(row);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(number);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(priceMultiplier);

    Hall = hall;
    HallId = hall.Id;
    Row = row;
    Number = number;
    Tier = tier;
    PriceMultiplier = priceMultiplier;
  }
}
