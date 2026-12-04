using MovieReservation.Application.Common.Exceptions;
using MovieReservation.Application.DTOs.Auth;
using MovieReservation.Application.Interfaces.Persistence;
using MovieReservation.Application.Interfaces.Security;
using MovieReservation.Application.Interfaces.Services;
using MovieReservation.Domain.Entities;
using MovieReservation.Domain.Enums;

namespace MovieReservation.Application.Services;

public sealed class AuthService(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator) : IAuthService
{
  private const int MinPasswordLength = 6;

  public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(request);

    if (string.IsNullOrWhiteSpace(request.Name))
    {
      throw new ValidationException("Name is required.");
    }

    if (string.IsNullOrWhiteSpace(request.Email))
    {
      throw new ValidationException("Email is required.");
    }

    if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < MinPasswordLength)
    {
      throw new ValidationException($"Password must be at least {MinPasswordLength} characters long.");
    }

    var normalizedEmail = request.Email.Trim().ToLowerInvariant();
    if (await userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
    {
      throw new ConflictException($"A user with email '{normalizedEmail}' already exists.");
    }

    var passwordHash = passwordHasher.Hash(request.Password);
    var user = new User(request.Name.Trim(), normalizedEmail, passwordHash, UserRole.Customer);

    await userRepository.AddAsync(user, cancellationToken);
    await unitOfWork.SaveChangesAsync(cancellationToken);

    var token = jwtTokenGenerator.GenerateToken(user);
    return new AuthResponse(user.Id, user.Name, user.Email, user.Role, token);
  }

  public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(request);

    if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
    {
      throw new ValidationException("Email and password are required.");
    }

    var normalizedEmail = request.Email.Trim().ToLowerInvariant();
    var user = await userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
    if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
    {
      throw new UnauthorizedException("Invalid email or password.");
    }

    var token = jwtTokenGenerator.GenerateToken(user);
    return new AuthResponse(user.Id, user.Name, user.Email, user.Role, token);
  }
}
