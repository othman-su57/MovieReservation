using MovieReservation.Domain.Enums;

namespace MovieReservation.Application.DTOs.Showtimes;

public sealed record CreateShowtimeRequest(
    int MovieId,
    int HallId,
    DateTimeOffset StartTime,
    decimal BasePrice);

public sealed record ShowtimeResponse(
    int Id,
    int MovieId,
    string MovieTitle,
    int HallId,
    string HallName,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    decimal BasePrice);

public sealed record ShowtimeSeatStatusResponse(
    int SeatId,
    string Row,
    int Number,
    SeatTier Tier,
    decimal PriceMultiplier,
    decimal CalculatedPrice,
    bool IsAvailable);

public sealed record ShowtimeSeatMapResponse(
    int ShowtimeId,
    int MovieId,
    string MovieTitle,
    int HallId,
    string HallName,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    decimal BasePrice,
    IReadOnlyCollection<ShowtimeSeatStatusResponse> Seats);
