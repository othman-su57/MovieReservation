using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieReservation.Application.DTOs.Halls;
using MovieReservation.Application.Interfaces.Services;
using MovieReservation.Domain.Enums;

namespace MovieReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HallsController(IHallService hallService) : ControllerBase
{
  [AllowAnonymous]
  [HttpGet]
  [ProducesResponseType(typeof(IReadOnlyList<HallResponse>), StatusCodes.Status200OK)]
  public async Task<ActionResult<IReadOnlyList<HallResponse>>> GetAll(CancellationToken cancellationToken)
  {
    var halls = await hallService.GetAllHallsAsync(cancellationToken);
    return Ok(halls);
  }

  [AllowAnonymous]
  [HttpGet("{id:int}")]
  [ProducesResponseType(typeof(HallResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  public async Task<ActionResult<HallResponse>> GetById(int id, CancellationToken cancellationToken)
  {
    var hall = await hallService.GetHallByIdAsync(id, cancellationToken);
    return Ok(hall);
  }

  [Authorize(Roles = nameof(UserRole.Admin))]
  [HttpPost]
  [ProducesResponseType(typeof(HallResponse), StatusCodes.Status201Created)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
  public async Task<ActionResult<HallResponse>> Create(
      [FromBody] CreateHallRequest request,
      CancellationToken cancellationToken)
  {
    var hall = await hallService.CreateHallAsync(request, cancellationToken);
    return CreatedAtAction(nameof(GetById), new { id = hall.Id }, hall);
  }
}
