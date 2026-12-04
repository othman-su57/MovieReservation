namespace MovieReservation.Domain.Entities;

public class ReservationSeat
{
  public int Id { get; private set; }

  public int ReservationId { get; private set; }

  public int ShowtimeId { get; private set; }

  public int SeatId { get; private set; }

  public decimal PricePaid { get; private set; }

  public bool IsActive { get; private set; }

  // Navigation Properties
  public Reservation Reservation { get; private set; } = null!;

  public Showtime Showtime { get; private set; } = null!;

  public Seat Seat { get; private set; } = null!;

  private ReservationSeat() { }

  internal ReservationSeat(
      int reservationId,
      int showtimeId,
      int seatId,
      decimal pricePaid,
      bool isActive = true)
  {
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(reservationId);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(showtimeId);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seatId);
    ArgumentOutOfRangeException.ThrowIfNegative(pricePaid);

    ReservationId = reservationId;
    ShowtimeId = showtimeId;
    SeatId = seatId;
    PricePaid = pricePaid;
    IsActive = isActive;
  }

  internal ReservationSeat(
      Reservation reservation,
      int seatId,
      decimal pricePaid)
  {
    ArgumentNullException.ThrowIfNull(reservation);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seatId);
    ArgumentOutOfRangeException.ThrowIfNegative(pricePaid);

    Reservation = reservation;
    ReservationId = reservation.Id;
    ShowtimeId = reservation.ShowtimeId;
    SeatId = seatId;
    PricePaid = pricePaid;
    IsActive = true;
  }

  internal void Deactivate()
  {
    IsActive = false;
  }
}
