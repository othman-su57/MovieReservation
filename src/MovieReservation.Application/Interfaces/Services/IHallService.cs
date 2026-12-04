using MovieReservation.Application.DTOs.Halls;

namespace MovieReservation.Application.Interfaces.Services;

public interface IHallService
{
  Task<HallResponse> CreateHallAsync(CreateHallRequest request, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<HallResponse>> GetAllHallsAsync(CancellationToken cancellationToken = default);

  Task<HallResponse> GetHallByIdAsync(int id, CancellationToken cancellationToken = default);
}
