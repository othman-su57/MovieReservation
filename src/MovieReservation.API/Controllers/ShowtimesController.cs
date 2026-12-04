using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieReservation.Application.DTOs.Showtimes;
using MovieReservation.Application.Interfaces.Services;
using MovieReservation.Domain.Enums;

namespace MovieReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ShowtimesController(IShowtimeService showtimeService) : ControllerBase
{
  [AllowAnonymous]
  [HttpGet]
  [ProducesResponseType(typeof(IReadOnlyList<ShowtimeResponse>), StatusCodes.Status200OK)]
  public async Task<ActionResult<IReadOnlyList<ShowtimeResponse>>> GetUpcoming(
      [FromQuery] int? movieId,
      [FromQuery] int? hallId,
      CancellationToken cancellationToken)
  {
    var showtimes = await showtimeService.GetUpcomingShowtimesAsync(movieId, hallId, cancellationToken);
    return Ok(showtimes);
  }

  [AllowAnonymous]
  [HttpGet("{id:int}/seats")]
  [ProducesResponseType(typeof(ShowtimeSeatMapResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  public async Task<ActionResult<ShowtimeSeatMapResponse>> GetSeatMap(int id, CancellationToken cancellationToken)
  {
    var seatMap = await showtimeService.GetShowtimeSeatMapAsync(id, cancellationToken);
    return Ok(seatMap);
  }

  [Authorize(Roles = nameof(UserRole.Admin))]
  [HttpPost]
  [ProducesResponseType(typeof(ShowtimeResponse), StatusCodes.Status201Created)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
  public async Task<ActionResult<ShowtimeResponse>> Create(
      [FromBody] CreateShowtimeRequest request,
      CancellationToken cancellationToken)
  {
    var showtime = await showtimeService.CreateShowtimeAsync(request, cancellationToken);
    return CreatedAtAction(nameof(GetSeatMap), new { id = showtime.Id }, showtime);
  }
}
