using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MovieReservation.Application.Interfaces.Persistence;
using MovieReservation.Application.Interfaces.Security;
using MovieReservation.Infrastructure.Persistence;
using MovieReservation.Infrastructure.Persistence.Repositories;
using MovieReservation.Infrastructure.Security;

namespace MovieReservation.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(
      this IServiceCollection services,
      IConfiguration configuration)
  {
    var connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

    services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(connectionString));

    services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

    services.AddScoped<IMovieRepository, MovieRepository>();
    services.AddScoped<IHallRepository, HallRepository>();
    services.AddScoped<IShowtimeRepository, ShowtimeRepository>();
    services.AddScoped<IReservationRepository, ReservationRepository>();
    services.AddScoped<IUserRepository, UserRepository>();

    var jwtSection = configuration.GetSection(JwtOptions.SectionName);
    services.Configure<JwtOptions>(options =>
    {
      options.SecretKey = jwtSection["SecretKey"] ?? string.Empty;
      options.Issuer = jwtSection["Issuer"] ?? string.Empty;
      options.Audience = jwtSection["Audience"] ?? string.Empty;
      options.ExpirationMinutes = int.TryParse(jwtSection["ExpirationMinutes"], out var minutes) ? minutes : 60;
    });

    services.AddSingleton<IPasswordHasher, PasswordHasher>();
    services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

    return services;
  }
}
