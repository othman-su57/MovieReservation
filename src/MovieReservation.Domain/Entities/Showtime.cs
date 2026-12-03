namespace MovieReservation.Domain.Entities;

public class Showtime
{
  public int Id { get; set; }

  public int MovieId { get; set; }

  public int HallId { get; set; }

  public DateTimeOffset StartTime { get; set; }

  public DateTimeOffset EndTime { get; set; }

  public decimal BasePrice { get; set; }

  // Navigation Properties
  public Movie Movie { get; set; } = null!;

  public Hall Hall { get; set; } = null!;

  public ICollection<Reservation> Reservations { get; set; }
      = new HashSet<Reservation>();

  public ICollection<ReservationSeat> ReservationSeats { get; set; }
      = new HashSet<ReservationSeat>();
}
