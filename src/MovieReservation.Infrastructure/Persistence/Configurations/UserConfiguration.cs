using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Infrastructure.Persistence.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
  public void Configure(EntityTypeBuilder<User> builder)
  {
    builder.ToTable("Users");

    builder.HasKey(u => u.Id);

    builder.Property(u => u.Name)
        .IsRequired()
        .HasMaxLength(150);

    builder.Property(u => u.Email)
        .IsRequired()
        .HasMaxLength(256);

    builder.HasIndex(u => u.Email)
        .IsUnique();

    builder.Property(u => u.PasswordHash)
        .IsRequired()
        .HasMaxLength(512);

    builder.Property(u => u.Role)
        .HasConversion<string>()
        .HasMaxLength(20)
        .IsRequired();

    builder.Property(u => u.CreatedAt)
        .IsRequired();

    builder.HasMany(u => u.Reservations)
        .WithOne(r => r.User)
        .HasForeignKey(r => r.UserId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.Navigation(u => u.Reservations)
        .UsePropertyAccessMode(PropertyAccessMode.Field);
  }
}
