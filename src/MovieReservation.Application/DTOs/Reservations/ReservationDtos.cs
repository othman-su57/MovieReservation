using MovieReservation.Domain.Enums;

namespace MovieReservation.Application.DTOs.Reservations;

public sealed record CreateReservationRequest(
    int ShowtimeId,
    IReadOnlyCollection<int> SeatIds);

public sealed record ReservationSeatResponse(
    int SeatId,
    string Row,
    int Number,
    SeatTier Tier,
    decimal PricePaid,
    bool IsActive);

public sealed record ReservationResponse(
    int Id,
    int UserId,
    int ShowtimeId,
    string MovieTitle,
    string HallName,
    DateTimeOffset ShowtimeStartTime,
    ReservationStatus Status,
    decimal TotalPrice,
    DateTimeOffset CreatedAt,
    IReadOnlyCollection<ReservationSeatResponse> Seats);
