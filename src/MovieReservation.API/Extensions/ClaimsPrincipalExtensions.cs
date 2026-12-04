using System.Security.Claims;
using MovieReservation.Application.Common.Exceptions;
using MovieReservation.Domain.Enums;

namespace MovieReservation.API.Extensions;

internal static class ClaimsPrincipalExtensions
{
  public static int GetUserId(this ClaimsPrincipal user)
  {
    var rawUserId = user.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? user.FindFirstValue("sub");

    if (!int.TryParse(rawUserId, out var userId) || userId <= 0)
    {
      throw new UnauthorizedException("Invalid user authentication token.");
    }

    return userId;
  }

  public static bool IsAdmin(this ClaimsPrincipal user) =>
      user.IsInRole(nameof(UserRole.Admin));
}
