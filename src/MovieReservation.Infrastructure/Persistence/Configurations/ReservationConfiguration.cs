using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Infrastructure.Persistence.Configurations;

internal sealed class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
  public void Configure(EntityTypeBuilder<Reservation> builder)
  {
    builder.ToTable("Reservations");

    builder.HasKey(r => r.Id);

    builder.Property(r => r.Status)
        .HasConversion<string>()
        .HasMaxLength(20)
        .IsRequired();

    builder.Property(r => r.CreatedAt)
        .IsRequired();

    builder.HasIndex(r => r.UserId);
    builder.HasIndex(r => r.ShowtimeId);

    builder.HasMany(r => r.ReservationSeats)
        .WithOne(rs => rs.Reservation)
        .HasForeignKey(rs => rs.ReservationId)
        .OnDelete(DeleteBehavior.Cascade);

    builder.Navigation(r => r.ReservationSeats)
        .UsePropertyAccessMode(PropertyAccessMode.Field);
  }
}
