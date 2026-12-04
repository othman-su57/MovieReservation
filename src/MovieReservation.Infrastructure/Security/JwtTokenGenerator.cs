using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MovieReservation.Application.Interfaces.Security;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Infrastructure.Security;

internal sealed class JwtTokenGenerator(IOptions<JwtOptions> options) : IJwtTokenGenerator
{
  private readonly JwtOptions _options = options.Value;

  public string GenerateToken(User user)
  {
    ArgumentNullException.ThrowIfNull(user);

    if (string.IsNullOrWhiteSpace(_options.SecretKey) || Encoding.UTF8.GetByteCount(_options.SecretKey) < 32)
    {
      throw new InvalidOperationException("Jwt:SecretKey must be configured and at least 32 bytes long.");
    }

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey));
    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var claims = new List<Claim>
    {
      new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
      new(ClaimTypes.NameIdentifier, user.Id.ToString()),
      new(JwtRegisteredClaimNames.Email, user.Email),
      new(JwtRegisteredClaimNames.Name, user.Name),
      new(ClaimTypes.Role, user.Role.ToString()),
      new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

    var expiresAt = DateTime.UtcNow.AddMinutes(_options.ExpirationMinutes > 0 ? _options.ExpirationMinutes : 60);

    var token = new JwtSecurityToken(
        issuer: _options.Issuer,
        audience: _options.Audience,
        claims: claims,
        expires: expiresAt,
        signingCredentials: credentials);

    return new JwtSecurityTokenHandler().WriteToken(token);
  }
}
