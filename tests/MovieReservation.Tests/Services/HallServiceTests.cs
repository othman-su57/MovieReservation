using MovieReservation.Application.Common.Exceptions;
using MovieReservation.Application.DTOs.Halls;
using MovieReservation.Application.Services;
using MovieReservation.Domain.Enums;
using MovieReservation.Tests.Helpers;

namespace MovieReservation.Tests.Services;

public sealed class HallServiceTests
{
  [Fact]
  public async Task CreateHallAsync_SavesHallAndSeatsAtomicallyInSingleSaveCall()
  {
    var hallRepository = new InMemoryHallRepository();
    var unitOfWork = new FakeUnitOfWork();
    var service = new HallService(hallRepository, unitOfWork);

    var request = new CreateHallRequest(
        "IMAX 1",
        [
          new CreateSeatItemRequest("a", 1, SeatTier.Standard, 1.0m),
          new CreateSeatItemRequest("b", 2, SeatTier.VIP, 1.5m)
        ]);

    var response = await service.CreateHallAsync(request);

    Assert.Equal(1, unitOfWork.SaveCount);
    Assert.Single(hallRepository.Halls);
    Assert.Equal(2, response.Seats.Count);
    Assert.Equal("A", response.Seats.First().Row);
  }

  [Fact]
  public async Task CreateHallAsync_WhenDuplicateSeatCoordinatesProvided_ThrowsValidationExceptionWithoutSaving()
  {
    var hallRepository = new InMemoryHallRepository();
    var unitOfWork = new FakeUnitOfWork();
    var service = new HallService(hallRepository, unitOfWork);

    var request = new CreateHallRequest(
        "Hall 2",
        [
          new CreateSeatItemRequest("a", 1, SeatTier.Standard, 1.0m),
          new CreateSeatItemRequest(" A ", 1, SeatTier.VIP, 1.5m)
        ]);

    await Assert.ThrowsAsync<ValidationException>(() => service.CreateHallAsync(request));
    Assert.Equal(0, unitOfWork.SaveCount);
    Assert.Empty(hallRepository.Halls);
  }
}
