using MovieReservation.Domain.Enums;

namespace MovieReservation.Application.DTOs.Halls;

public sealed record CreateSeatItemRequest(
    string Row,
    int Number,
    SeatTier Tier,
    decimal PriceMultiplier);

public sealed record CreateHallRequest(
    string Name,
    IReadOnlyCollection<CreateSeatItemRequest> Seats);

public sealed record SeatResponse(
    int Id,
    string Row,
    int Number,
    SeatTier Tier,
    decimal PriceMultiplier);

public sealed record HallResponse(
    int Id,
    string Name,
    IReadOnlyCollection<SeatResponse> Seats);
