using MovieReservation.Application.Common.Exceptions;
using MovieReservation.Application.DTOs.Showtimes;
using MovieReservation.Application.Services;
using MovieReservation.Domain.Entities;
using MovieReservation.Tests.Helpers;

namespace MovieReservation.Tests.Services;

public sealed class ShowtimeServiceTests
{
  private static (ShowtimeService Service, InMemoryShowtimeRepository ShowtimeRepo) CreateService(
      int movieDurationMinutes = 120)
  {
    var movieRepo = new InMemoryMovieRepository();
    var hallRepo = new InMemoryHallRepository();
    var showtimeRepo = new InMemoryShowtimeRepository();
    var reservationRepo = new InMemoryReservationRepository();
    var unitOfWork = new FakeUnitOfWork();

    movieRepo.Seed(new Movie("Dune", "Sci-fi", movieDurationMinutes, "Sci-Fi").WithId(1));
    hallRepo.Seed(new Hall("Hall 1").WithId(1));

    var service = new ShowtimeService(showtimeRepo, movieRepo, hallRepo, reservationRepo, unitOfWork);
    return (service, showtimeRepo);
  }

  [Fact]
  public async Task CreateShowtimeAsync_WhenOverlappingShowtimeExists_ThrowsConflictException()
  {
    var (service, showtimeRepo) = CreateService(movieDurationMinutes: 120);
    var baseStart = DateTimeOffset.UtcNow.AddDays(1);
    showtimeRepo.Seed(new Showtime(1, 1, baseStart, baseStart.AddMinutes(120), 10m).WithId(1));

    // Overlaps by 60 minutes
    var overlappingRequest = new CreateShowtimeRequest(1, 1, baseStart.AddMinutes(60), 12m);

    await Assert.ThrowsAsync<ConflictException>(() => service.CreateShowtimeAsync(overlappingRequest));
  }

  [Fact]
  public async Task CreateShowtimeAsync_WhenAdjacentToExistingShowtime_SucceedsAndComputesEndTime()
  {
    var (service, showtimeRepo) = CreateService(movieDurationMinutes: 120);
    var baseStart = DateTimeOffset.UtcNow.AddDays(1);
    showtimeRepo.Seed(new Showtime(1, 1, baseStart, baseStart.AddMinutes(120), 10m).WithId(1));

    // Starts exactly when the previous ends -> allowed
    var adjacentRequest = new CreateShowtimeRequest(1, 1, baseStart.AddMinutes(120), 12m);

    var response = await service.CreateShowtimeAsync(adjacentRequest);

    Assert.Equal(baseStart.AddMinutes(120), response.StartTime);
    Assert.Equal(baseStart.AddMinutes(240), response.EndTime);
  }

  [Fact]
  public async Task CreateShowtimeAsync_WhenStartTimeInPast_ThrowsValidationException()
  {
    var (service, _) = CreateService();
    var pastRequest = new CreateShowtimeRequest(1, 1, DateTimeOffset.UtcNow.AddMinutes(-5), 10m);

    await Assert.ThrowsAsync<ValidationException>(() => service.CreateShowtimeAsync(pastRequest));
  }
}
