using MovieReservation.Application.Common.Exceptions;
using MovieReservation.Application.DTOs.Reservations;
using MovieReservation.Application.Services;
using MovieReservation.Domain.Entities;
using MovieReservation.Domain.Enums;
using MovieReservation.Tests.Helpers;

namespace MovieReservation.Tests.Services;

public sealed class ReservationServiceTests
{
  private static (
      ReservationService Service,
      InMemoryReservationRepository ReservationRepo,
      FakeUnitOfWork UnitOfWork,
      Reservation ExistingReservation) CreateReservationScenario(
          int ownerUserId = 1,
          DateTimeOffset? showtimeStart = null)
  {
    var userRepo = new InMemoryUserRepository();
    var hallRepo = new InMemoryHallRepository();
    var showtimeRepo = new InMemoryShowtimeRepository();
    var reservationRepo = new InMemoryReservationRepository();
    var unitOfWork = new FakeUnitOfWork();

    userRepo.Seed(
        new User("Owner", "owner@example.com", "hash", UserRole.Customer).WithId(ownerUserId),
        new User("Other", "other@example.com", "hash", UserRole.Customer).WithId(2),
        new User("Admin", "admin@example.com", "hash", UserRole.Admin).WithId(99));

    var movie = new Movie("Inception", "Dream heist", 148, "Sci-Fi").WithId(1);
    var hall = new Hall("Hall A").WithId(1);
    var seat1 = hall.AddSeat("A", 1, SeatTier.Standard, 1.0m).WithId(10);
    var seat2 = hall.AddSeat("A", 2, SeatTier.VIP, 1.5m).WithId(11);

    var start = showtimeStart ?? DateTimeOffset.UtcNow.AddDays(1);
    var showtime = new Showtime(movie.Id, hall.Id, start, start.AddMinutes(148), 10.00m).WithId(1);
    showtime.SetNavigation(nameof(Showtime.Movie), movie);
    showtime.SetNavigation(nameof(Showtime.Hall), hall);

    var reservation = new Reservation(ownerUserId, showtime.Id).WithId(100);
    reservation.SetNavigation(nameof(Reservation.Showtime), showtime);
    var rs1 = reservation.AddSeat(seat1.Id, 10.00m);
    rs1.SetNavigation(nameof(ReservationSeat.Seat), seat1);
    var rs2 = reservation.AddSeat(seat2.Id, 15.00m);
    rs2.SetNavigation(nameof(ReservationSeat.Seat), seat2);

    hallRepo.Seed(hall);
    showtimeRepo.Seed(showtime);
    reservationRepo.Seed(reservation);

    var service = new ReservationService(reservationRepo, showtimeRepo, hallRepo, userRepo, unitOfWork);
    return (service, reservationRepo, unitOfWork, reservation);
  }

  [Fact]
  public async Task CancelReservationAsync_ByOwner_CancelsReservationAndDeactivatesAllSeats()
  {
    var (service, _, unitOfWork, reservation) = CreateReservationScenario(ownerUserId: 1);

    await service.CancelReservationAsync(reservation.Id, requestingUserId: 1, isAdmin: false);

    Assert.Equal(ReservationStatus.Cancelled, reservation.Status);
    Assert.All(reservation.ReservationSeats, rs => Assert.False(rs.IsActive));
    Assert.Equal(1, unitOfWork.SaveCount);
  }

  [Fact]
  public async Task CancelReservationAsync_ByAdminForAnotherUsersReservation_Succeeds()
  {
    var (service, _, unitOfWork, reservation) = CreateReservationScenario(ownerUserId: 1);

    await service.CancelReservationAsync(reservation.Id, requestingUserId: 99, isAdmin: true);

    Assert.Equal(ReservationStatus.Cancelled, reservation.Status);
    Assert.Equal(1, unitOfWork.SaveCount);
  }

  [Fact]
  public async Task CancelReservationAsync_ByDifferentCustomer_ThrowsForbiddenException()
  {
    var (service, _, unitOfWork, reservation) = CreateReservationScenario(ownerUserId: 1);

    await Assert.ThrowsAsync<ForbiddenException>(() =>
        service.CancelReservationAsync(reservation.Id, requestingUserId: 2, isAdmin: false));

    Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
    Assert.Equal(0, unitOfWork.SaveCount);
  }

  [Fact]
  public async Task CancelReservationAsync_WhenAlreadyCancelled_ThrowsConflictException()
  {
    var (service, _, _, reservation) = CreateReservationScenario(ownerUserId: 1);
    await service.CancelReservationAsync(reservation.Id, requestingUserId: 1, isAdmin: false);

    await Assert.ThrowsAsync<ConflictException>(() =>
        service.CancelReservationAsync(reservation.Id, requestingUserId: 1, isAdmin: false));
  }

  [Fact]
  public async Task CancelReservationAsync_WhenShowtimeAlreadyStarted_ThrowsConflictException()
  {
    var (service, _, _, reservation) = CreateReservationScenario(
        ownerUserId: 1,
        showtimeStart: DateTimeOffset.UtcNow.AddMinutes(-10));

    await Assert.ThrowsAsync<ConflictException>(() =>
        service.CancelReservationAsync(reservation.Id, requestingUserId: 1, isAdmin: false));
  }

  [Fact]
  public async Task GetReservationByIdAsync_EnforcesOwnershipAndAllowsAdmin()
  {
    var (service, _, _, reservation) = CreateReservationScenario(ownerUserId: 1);

    var ownerResult = await service.GetReservationByIdAsync(reservation.Id, requestingUserId: 1, isAdmin: false);
    Assert.Equal(25.00m, ownerResult.TotalPrice);

    var adminResult = await service.GetReservationByIdAsync(reservation.Id, requestingUserId: 99, isAdmin: true);
    Assert.Equal(reservation.Id, adminResult.Id);

    await Assert.ThrowsAsync<ForbiddenException>(() =>
        service.GetReservationByIdAsync(reservation.Id, requestingUserId: 2, isAdmin: false));
  }

  [Fact]
  public async Task CreateReservationAsync_AfterPreviousReservationCancelled_AllowsRebookingSameSeat()
  {
    var (service, _, _, reservation) = CreateReservationScenario(ownerUserId: 1);
    await service.CancelReservationAsync(reservation.Id, requestingUserId: 1, isAdmin: false);

    var rebookResult = await service.CreateReservationAsync(
        userId: 2,
        new CreateReservationRequest(ShowtimeId: 1, SeatIds: [11]));

    Assert.Equal(ReservationStatus.Confirmed, rebookResult.Status);
    Assert.Equal(15.00m, rebookResult.TotalPrice);
  }
}
