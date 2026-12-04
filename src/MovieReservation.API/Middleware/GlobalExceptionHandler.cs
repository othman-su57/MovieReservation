using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieReservation.Application.Common.Exceptions;
using Npgsql;

namespace MovieReservation.API.Middleware;

internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
  public async ValueTask<bool> TryHandleAsync(
      HttpContext httpContext,
      Exception exception,
      CancellationToken cancellationToken)
  {
    var (statusCode, title, detail) = MapException(exception);

    if (statusCode >= StatusCodes.Status500InternalServerError)
    {
      logger.LogError(exception, "Unhandled exception while processing {Method} {Path}",
          httpContext.Request.Method, httpContext.Request.Path);
    }
    else
    {
      logger.LogWarning("Handled application exception ({StatusCode}): {Message}",
          statusCode, exception.Message);
    }

    var problemDetails = new ProblemDetails
    {
      Status = statusCode,
      Title = title,
      Detail = detail,
      Instance = httpContext.Request.Path
    };

    httpContext.Response.StatusCode = statusCode;
    await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
    return true;
  }

  private static (int StatusCode, string Title, string Detail) MapException(Exception exception) =>
      exception switch
      {
        ValidationException => (StatusCodes.Status400BadRequest, "Validation Error", exception.Message),
        UnauthorizedException => (StatusCodes.Status401Unauthorized, "Unauthorized", exception.Message),
        ForbiddenException => (StatusCodes.Status403Forbidden, "Forbidden", exception.Message),
        NotFoundException => (StatusCodes.Status404NotFound, "Not Found", exception.Message),
        ConflictException => (StatusCodes.Status409Conflict, "Conflict", exception.Message),
        DbUpdateException dbEx when dbEx.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } =>
            (StatusCodes.Status409Conflict, "Conflict", "A conflicting record already exists (e.g. seat already reserved)."),
        DbUpdateException dbEx when dbEx.InnerException is PostgresException { SqlState: PostgresErrorCodes.ExclusionViolation } =>
            (StatusCodes.Status409Conflict, "Conflict", "The hall already has an overlapping showtime during this time slot."),
        _ => (StatusCodes.Status500InternalServerError, "Internal Server Error", "An unexpected error occurred.")
      };
}
