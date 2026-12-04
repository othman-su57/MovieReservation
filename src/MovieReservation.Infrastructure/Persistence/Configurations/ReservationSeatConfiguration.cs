using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Infrastructure.Persistence.Configurations;

internal sealed class ReservationSeatConfiguration : IEntityTypeConfiguration<ReservationSeat>
{
  public void Configure(EntityTypeBuilder<ReservationSeat> builder)
  {
    builder.ToTable("ReservationSeats");

    builder.HasKey(rs => rs.Id);

    builder.Property(rs => rs.PricePaid)
        .HasPrecision(10, 2)
        .IsRequired();

    builder.Property(rs => rs.IsActive)
        .IsRequired();

    builder.HasIndex(rs => new { rs.ReservationId, rs.SeatId })
        .IsUnique();

    // Prevent double-booking the same seat for the same showtime across concurrent transactions.
    builder.HasIndex(rs => new { rs.ShowtimeId, rs.SeatId })
        .IsUnique()
        .HasFilter("\"IsActive\" = true");
  }
}
