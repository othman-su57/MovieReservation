using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Infrastructure.Persistence.Configurations;

internal sealed class HallConfiguration : IEntityTypeConfiguration<Hall>
{
  public void Configure(EntityTypeBuilder<Hall> builder)
  {
    builder.ToTable("Halls");

    builder.HasKey(h => h.Id);

    builder.Property(h => h.Name)
        .IsRequired()
        .HasMaxLength(100);

    builder.HasIndex(h => h.Name)
        .IsUnique();

    builder.HasMany(h => h.Seats)
        .WithOne(s => s.Hall)
        .HasForeignKey(s => s.HallId)
        .OnDelete(DeleteBehavior.Cascade);

    builder.Navigation(h => h.Seats)
        .UsePropertyAccessMode(PropertyAccessMode.Field);

    builder.HasMany(h => h.Showtimes)
        .WithOne(s => s.Hall)
        .HasForeignKey(s => s.HallId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.Navigation(h => h.Showtimes)
        .UsePropertyAccessMode(PropertyAccessMode.Field);
  }
}
