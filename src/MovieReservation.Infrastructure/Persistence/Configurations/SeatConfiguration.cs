using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Infrastructure.Persistence.Configurations;

internal sealed class SeatConfiguration : IEntityTypeConfiguration<Seat>
{
  public void Configure(EntityTypeBuilder<Seat> builder)
  {
    builder.ToTable("Seats");

    builder.HasKey(s => s.Id);

    builder.Property(s => s.Row)
        .IsRequired()
        .HasMaxLength(10);

    builder.Property(s => s.Number)
        .IsRequired();

    builder.Property(s => s.Tier)
        .HasConversion<string>()
        .HasMaxLength(20)
        .IsRequired();

    builder.Property(s => s.PriceMultiplier)
        .HasPrecision(5, 2)
        .IsRequired();

    builder.HasIndex(s => new { s.HallId, s.Row, s.Number })
        .IsUnique();

    builder.HasMany(s => s.ReservationSeats)
        .WithOne(rs => rs.Seat)
        .HasForeignKey(rs => rs.SeatId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.Navigation(s => s.ReservationSeats)
        .UsePropertyAccessMode(PropertyAccessMode.Field);
  }
}
