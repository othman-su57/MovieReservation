using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MovieReservation.Domain.Entities;
using MovieReservation.Domain.Enums;
using MovieReservation.Infrastructure.Security;
using MovieReservation.Tests.Helpers;

namespace MovieReservation.Tests.Security;

public sealed class JwtTokenGeneratorTests
{
  private static JwtOptions CreateValidOptions() => new()
  {
    SecretKey = "SuperSecretTestSigningKeyAtLeast32BytesLong!",
    Issuer = "MovieReservationApi",
    Audience = "MovieReservationClients",
    ExpirationMinutes = 30
  };

  [Fact]
  public void GenerateToken_ProducesValidTokenWithExpectedClaims()
  {
    var options = CreateValidOptions();
    var generator = new JwtTokenGenerator(Options.Create(options));
    var user = new User("Othman", "othman@example.com", "hashed", UserRole.Admin).WithId(42);

    var token = generator.GenerateToken(user);

    var handler = new JwtSecurityTokenHandler();
    var validationParameters = new TokenValidationParameters
    {
      ValidateIssuer = true,
      ValidateAudience = true,
      ValidateLifetime = true,
      ValidateIssuerSigningKey = true,
      ValidIssuer = options.Issuer,
      ValidAudience = options.Audience,
      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SecretKey)),
      ClockSkew = TimeSpan.Zero
    };

    var principal = handler.ValidateToken(token, validationParameters, out var validatedToken);

    Assert.NotNull(validatedToken);
    Assert.Equal("42", principal.FindFirst(ClaimTypes.NameIdentifier)?.Value);
    Assert.Equal("othman@example.com", principal.FindFirst(ClaimTypes.Email)?.Value);
    Assert.Equal("Admin", principal.FindFirst(ClaimTypes.Role)?.Value);
  }

  [Fact]
  public void ValidateToken_WithWrongSigningKey_ThrowsSecurityTokenException()
  {
    var options = CreateValidOptions();
    var generator = new JwtTokenGenerator(Options.Create(options));
    var user = new User("Customer", "cust@example.com", "hashed", UserRole.Customer).WithId(7);

    var token = generator.GenerateToken(user);

    var handler = new JwtSecurityTokenHandler();
    var wrongParameters = new TokenValidationParameters
    {
      ValidateIssuer = true,
      ValidateAudience = true,
      ValidateLifetime = true,
      ValidateIssuerSigningKey = true,
      ValidIssuer = options.Issuer,
      ValidAudience = options.Audience,
      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("DifferentSecretKeyAlsoAtLeast32BytesLong!!")),
      ClockSkew = TimeSpan.Zero
    };

    Assert.ThrowsAny<SecurityTokenException>(() => handler.ValidateToken(token, wrongParameters, out _));
  }

  [Fact]
  public void GenerateToken_WithShortSecretKey_ThrowsInvalidOperationException()
  {
    var options = new JwtOptions
    {
      SecretKey = "too-short",
      Issuer = "MovieReservationApi",
      Audience = "MovieReservationClients"
    };
    var generator = new JwtTokenGenerator(Options.Create(options));
    var user = new User("Customer", "cust@example.com", "hashed", UserRole.Customer).WithId(1);

    Assert.Throws<InvalidOperationException>(() => generator.GenerateToken(user));
  }
}
