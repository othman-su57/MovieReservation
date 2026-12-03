using MovieReservation.Domain.Enums;

namespace MovieReservation.Domain.Entities;

public class Seat
{
  public int Id { get; set; }

  public int HallId { get; set; }

  public string Row { get; set; } = string.Empty;

  public int Number { get; set; }

  public SeatTier Tier { get; set; }

  public decimal PriceMultiplier { get; set; }

  // Navigation Properties
  public Hall Hall { get; set; } = null!;

  public ICollection<ReservationSeat> ReservationSeats { get; set; }
      = new HashSet<ReservationSeat>();
}
