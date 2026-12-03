using MovieReservation.Domain.Enums;

namespace MovieReservation.Domain.Entities;

public class Reservation
{
  public int Id { get; set; }

  public int UserId { get; set; }

  public int ShowtimeId { get; set; }

  public ReservationStatus Status { get; set; }

  public DateTimeOffset CreatedAt { get; set; }

  // Navigation Properties
  public User User { get; set; } = null!;

  public Showtime Showtime { get; set; } = null!;

  public ICollection<ReservationSeat> ReservationSeats { get; set; }
      = new HashSet<ReservationSeat>();
}
