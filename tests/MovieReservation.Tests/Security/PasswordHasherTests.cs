using MovieReservation.Infrastructure.Security;

namespace MovieReservation.Tests.Security;

public sealed class PasswordHasherTests
{
  private readonly PasswordHasher _hasher = new();

  [Fact]
  public void Hash_ReturnsSaltedHashDifferentFromPlaintext()
  {
    const string password = "StrongPassword123!";

    var hash1 = _hasher.Hash(password);
    var hash2 = _hasher.Hash(password);

    Assert.NotEqual(password, hash1);
    Assert.NotEqual(hash1, hash2);
    Assert.Equal(3, hash1.Split('.').Length);
  }

  [Fact]
  public void Verify_WithCorrectPassword_ReturnsTrue()
  {
    const string password = "StrongPassword123!";
    var hash = _hasher.Hash(password);

    Assert.True(_hasher.Verify(password, hash));
  }

  [Fact]
  public void Verify_WithWrongPassword_ReturnsFalse()
  {
    var hash = _hasher.Hash("CorrectPassword123!");

    Assert.False(_hasher.Verify("WrongPassword123!", hash));
  }

  [Theory]
  [InlineData("")]
  [InlineData("invalid-format")]
  [InlineData("0.salt.hash")]
  [InlineData("100000.not_base64!.not_base64!")]
  public void Verify_WithMalformedHash_ReturnsFalse(string malformedHash)
  {
    Assert.False(_hasher.Verify("Password123!", malformedHash));
  }
}
