using MovieReservation.Application.DTOs.Showtimes;

namespace MovieReservation.Application.Interfaces.Services;

public interface IShowtimeService
{
  Task<ShowtimeResponse> CreateShowtimeAsync(CreateShowtimeRequest request, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<ShowtimeResponse>> GetUpcomingShowtimesAsync(
      int? movieId = null,
      int? hallId = null,
      CancellationToken cancellationToken = default);

  Task<ShowtimeSeatMapResponse> GetShowtimeSeatMapAsync(int showtimeId, CancellationToken cancellationToken = default);
}
