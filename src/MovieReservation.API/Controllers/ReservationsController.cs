using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieReservation.API.Extensions;
using MovieReservation.Application.DTOs.Reservations;
using MovieReservation.Application.Interfaces.Services;

namespace MovieReservation.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class ReservationsController(IReservationService reservationService) : ControllerBase
{
  [HttpPost]
  [ProducesResponseType(typeof(ReservationResponse), StatusCodes.Status201Created)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
  public async Task<ActionResult<ReservationResponse>> Create(
      [FromBody] CreateReservationRequest request,
      CancellationToken cancellationToken)
  {
    var userId = User.GetUserId();
    var reservation = await reservationService.CreateReservationAsync(userId, request, cancellationToken);
    return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
  }

  [HttpGet("my")]
  [ProducesResponseType(typeof(IReadOnlyList<ReservationResponse>), StatusCodes.Status200OK)]
  public async Task<ActionResult<IReadOnlyList<ReservationResponse>>> GetMyReservations(
      CancellationToken cancellationToken)
  {
    var userId = User.GetUserId();
    var reservations = await reservationService.GetUserReservationsAsync(userId, cancellationToken);
    return Ok(reservations);
  }

  [HttpGet("{id:int}")]
  [ProducesResponseType(typeof(ReservationResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  public async Task<ActionResult<ReservationResponse>> GetById(int id, CancellationToken cancellationToken)
  {
    var reservation = await reservationService.GetReservationByIdAsync(
        id,
        User.GetUserId(),
        User.IsAdmin(),
        cancellationToken);

    return Ok(reservation);
  }

  [HttpPost("{id:int}/cancel")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
  public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
  {
    await reservationService.CancelReservationAsync(
        id,
        User.GetUserId(),
        User.IsAdmin(),
        cancellationToken);

    return NoContent();
  }
}
