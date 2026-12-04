using MovieReservation.Domain.Enums;

namespace MovieReservation.Domain.Entities;

public class User
{
  public int Id { get; private set; }

  public string Name { get; private set; } = string.Empty;

  public string Email { get; private set; } = string.Empty;

  public string PasswordHash { get; private set; } = string.Empty;

  public UserRole Role { get; private set; }

  public DateTimeOffset CreatedAt { get; private set; }

  // Navigation Properties
  private readonly HashSet<Reservation> _reservations = new();
  public IReadOnlyCollection<Reservation> Reservations => _reservations;

  private User() { }

  public User(
      string name,
      string email,
      string passwordHash,
      UserRole role = UserRole.Customer)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(name);
    ArgumentException.ThrowIfNullOrWhiteSpace(email);
    ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

    Name = name;
    Email = email;
    PasswordHash = passwordHash;
    Role = role;
    CreatedAt = DateTimeOffset.UtcNow;
  }
}
