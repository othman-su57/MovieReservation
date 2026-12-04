using MovieReservation.Domain.Entities;

namespace MovieReservation.Application.Interfaces.Security;

public interface IJwtTokenGenerator
{
  string GenerateToken(User user);
}
