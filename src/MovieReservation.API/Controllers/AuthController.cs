using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieReservation.Application.DTOs.Auth;
using MovieReservation.Application.Interfaces.Services;

namespace MovieReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
  [AllowAnonymous]
  [HttpPost("register")]
  [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
  public async Task<ActionResult<AuthResponse>> Register(
      [FromBody] RegisterRequest request,
      CancellationToken cancellationToken)
  {
    var response = await authService.RegisterAsync(request, cancellationToken);
    return StatusCode(StatusCodes.Status201Created, response);
  }

  [AllowAnonymous]
  [HttpPost("login")]
  [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
  public async Task<ActionResult<AuthResponse>> Login(
      [FromBody] LoginRequest request,
      CancellationToken cancellationToken)
  {
    var response = await authService.LoginAsync(request, cancellationToken);
    return Ok(response);
  }
}
