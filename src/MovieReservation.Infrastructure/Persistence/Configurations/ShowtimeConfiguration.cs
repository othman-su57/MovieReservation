using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Infrastructure.Persistence.Configurations;

internal sealed class ShowtimeConfiguration : IEntityTypeConfiguration<Showtime>
{
  public void Configure(EntityTypeBuilder<Showtime> builder)
  {
    builder.ToTable("Showtimes", tableBuilder =>
        tableBuilder.HasCheckConstraint("CK_Showtimes_StartBeforeEnd", "\"EndTime\" > \"StartTime\""));

    builder.HasKey(s => s.Id);

    builder.Property(s => s.StartTime)
        .IsRequired();

    builder.Property(s => s.EndTime)
        .IsRequired();

    builder.Property(s => s.BasePrice)
        .HasPrecision(10, 2)
        .IsRequired();

    builder.HasIndex(s => new { s.HallId, s.StartTime, s.EndTime });

    builder.HasMany(s => s.Reservations)
        .WithOne(r => r.Showtime)
        .HasForeignKey(r => r.ShowtimeId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.Navigation(s => s.Reservations)
        .UsePropertyAccessMode(PropertyAccessMode.Field);

    builder.HasMany(s => s.ReservationSeats)
        .WithOne(rs => rs.Showtime)
        .HasForeignKey(rs => rs.ShowtimeId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.Navigation(s => s.ReservationSeats)
        .UsePropertyAccessMode(PropertyAccessMode.Field);
  }
}
