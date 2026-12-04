using MovieReservation.Domain.Enums;

namespace MovieReservation.Application.DTOs.Auth;

public sealed record RegisterRequest(
    string Name,
    string Email,
    string Password);

public sealed record LoginRequest(
    string Email,
    string Password);

public sealed record AuthResponse(
    int UserId,
    string Name,
    string Email,
    UserRole Role,
    string Token);
