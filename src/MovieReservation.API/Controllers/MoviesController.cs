using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieReservation.Application.DTOs.Movies;
using MovieReservation.Application.Interfaces.Services;
using MovieReservation.Domain.Enums;

namespace MovieReservation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class MoviesController(IMovieService movieService) : ControllerBase
{
  [AllowAnonymous]
  [HttpGet]
  [ProducesResponseType(typeof(IReadOnlyList<MovieResponse>), StatusCodes.Status200OK)]
  public async Task<ActionResult<IReadOnlyList<MovieResponse>>> GetAll(
      [FromQuery] string? genre,
      CancellationToken cancellationToken)
  {
    var movies = await movieService.GetAllMoviesAsync(genre, cancellationToken);
    return Ok(movies);
  }

  [AllowAnonymous]
  [HttpGet("{id:int}")]
  [ProducesResponseType(typeof(MovieResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  public async Task<ActionResult<MovieResponse>> GetById(int id, CancellationToken cancellationToken)
  {
    var movie = await movieService.GetMovieByIdAsync(id, cancellationToken);
    return Ok(movie);
  }

  [Authorize(Roles = nameof(UserRole.Admin))]
  [HttpPost]
  [ProducesResponseType(typeof(MovieResponse), StatusCodes.Status201Created)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
  public async Task<ActionResult<MovieResponse>> Create(
      [FromBody] CreateMovieRequest request,
      CancellationToken cancellationToken)
  {
    var movie = await movieService.CreateMovieAsync(request, cancellationToken);
    return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
  }

  [Authorize(Roles = nameof(UserRole.Admin))]
  [HttpDelete("{id:int}")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
  public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
  {
    await movieService.DeleteMovieAsync(id, cancellationToken);
    return NoContent();
  }
}
