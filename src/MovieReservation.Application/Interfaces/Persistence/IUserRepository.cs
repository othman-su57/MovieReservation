using MovieReservation.Domain.Entities;

namespace MovieReservation.Application.Interfaces.Persistence;

public interface IUserRepository
{
  Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

  Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

  Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);

  Task AddAsync(User user, CancellationToken cancellationToken = default);
}
