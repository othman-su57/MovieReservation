using MovieReservation.Application.DTOs.Reservations;

namespace MovieReservation.Application.Interfaces.Services;

public interface IReservationService
{
  Task<ReservationResponse> CreateReservationAsync(
      int userId,
      CreateReservationRequest request,
      CancellationToken cancellationToken = default);

  Task<ReservationResponse> GetReservationByIdAsync(
      int reservationId,
      int requestingUserId,
      bool isAdmin,
      CancellationToken cancellationToken = default);

  Task<IReadOnlyList<ReservationResponse>> GetUserReservationsAsync(
      int userId,
      CancellationToken cancellationToken = default);

  Task CancelReservationAsync(
      int reservationId,
      int requestingUserId,
      bool isAdmin,
      CancellationToken cancellationToken = default);
}
