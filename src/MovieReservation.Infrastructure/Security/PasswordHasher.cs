using System.Security.Cryptography;
using MovieReservation.Application.Interfaces.Security;

namespace MovieReservation.Infrastructure.Security;

internal sealed class PasswordHasher : IPasswordHasher
{
  private const int SaltSize = 16;
  private const int KeySize = 32;
  private const int Iterations = 100_000;
  private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

  public string Hash(string password)
  {
    ArgumentException.ThrowIfNullOrEmpty(password);

    var salt = RandomNumberGenerator.GetBytes(SaltSize);
    var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, KeySize);

    return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
  }

  public bool Verify(string password, string passwordHash)
  {
    if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(passwordHash))
    {
      return false;
    }

    var parts = passwordHash.Split('.');
    if (parts.Length != 3 || !int.TryParse(parts[0], out var iterations) || iterations <= 0)
    {
      return false;
    }

    try
    {
      var salt = Convert.FromBase64String(parts[1]);
      var expectedHash = Convert.FromBase64String(parts[2]);
      var actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, Algorithm, expectedHash.Length);

      return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
    catch (FormatException)
    {
      return false;
    }
  }
}
