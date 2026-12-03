using MovieReservation.Domain.Enums;

namespace MovieReservation.Domain.Entities;

public class User
{
  public int Id { get; set; }

  public string Name { get; set; } = string.Empty;

  public string Email { get; set; } = string.Empty;

  public string PasswordHash { get; set; } = string.Empty;

  public UserRole Role { get; set; }

  public DateTimeOffset CreatedAt { get; set; }

  // Navigation Properties
  public ICollection<Reservation> Reservations { get; set; }
      = new HashSet<Reservation>();
}
