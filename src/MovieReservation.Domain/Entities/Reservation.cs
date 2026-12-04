using MovieReservation.Domain.Enums;

namespace MovieReservation.Domain.Entities;

public class Reservation
{
  public int Id { get; private set; }

  public int UserId { get; private set; }

  public int ShowtimeId { get; private set; }

  public ReservationStatus Status { get; private set; }

  public DateTimeOffset CreatedAt { get; private set; }

  // Navigation Properties
  public User User { get; private set; } = null!;

  public Showtime Showtime { get; private set; } = null!;

  private readonly HashSet<ReservationSeat> _reservationSeats = new();
  public IReadOnlyCollection<ReservationSeat> ReservationSeats => _reservationSeats;

  private Reservation() { }

  public Reservation(
      int userId,
      int showtimeId,
      ReservationStatus status = ReservationStatus.Confirmed)
  {
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(showtimeId);

    UserId = userId;
    ShowtimeId = showtimeId;
    Status = status;
    CreatedAt = DateTimeOffset.UtcNow;
  }

  public ReservationSeat AddSeat(int seatId, decimal pricePaid)
  {
    if (Status == ReservationStatus.Cancelled)
    {
      throw new InvalidOperationException("Cannot add seats to a cancelled reservation.");
    }

    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seatId);

    if (_reservationSeats.Any(rs => rs.SeatId == seatId && rs.IsActive))
    {
      throw new InvalidOperationException($"Seat {seatId} is already added to this reservation.");
    }

    var reservationSeat = new ReservationSeat(this, seatId, pricePaid);
    _reservationSeats.Add(reservationSeat);
    return reservationSeat;
  }

  public void Cancel()
  {
    if (Status == ReservationStatus.Cancelled)
    {
      throw new InvalidOperationException("Reservation is already cancelled.");
    }

    Status = ReservationStatus.Cancelled;

    foreach (var reservationSeat in _reservationSeats)
    {
      reservationSeat.Deactivate();
    }
  }
}
