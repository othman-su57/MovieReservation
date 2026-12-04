namespace MovieReservation.Domain.Entities;

public class Showtime
{
  public int Id { get; private set; }

  public int MovieId { get; private set; }

  public int HallId { get; private set; }

  public DateTimeOffset StartTime { get; private set; }

  public DateTimeOffset EndTime { get; private set; }

  public decimal BasePrice { get; private set; }

  // Navigation Properties
  public Movie Movie { get; private set; } = null!;

  public Hall Hall { get; private set; } = null!;

  private readonly HashSet<Reservation> _reservations = new();
  public IReadOnlyCollection<Reservation> Reservations => _reservations;

  private readonly HashSet<ReservationSeat> _reservationSeats = new();
  public IReadOnlyCollection<ReservationSeat> ReservationSeats => _reservationSeats;

  private Showtime() { }

  public Showtime(
      int movieId,
      int hallId,
      DateTimeOffset startTime,
      DateTimeOffset endTime,
      decimal basePrice)
  {
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(movieId);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(hallId);

    if (endTime <= startTime)
    {
      throw new ArgumentException("End time must be after start time.", nameof(endTime));
    }

    ArgumentOutOfRangeException.ThrowIfNegative(basePrice);

    MovieId = movieId;
    HallId = hallId;
    StartTime = startTime.ToUniversalTime();
    EndTime = endTime.ToUniversalTime();
    BasePrice = basePrice;
  }
}
