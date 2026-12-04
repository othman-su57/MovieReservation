using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieReservation.Domain.Entities;

namespace MovieReservation.Infrastructure.Persistence.Configurations;

internal sealed class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
  public void Configure(EntityTypeBuilder<Movie> builder)
  {
    builder.ToTable("Movies");

    builder.HasKey(m => m.Id);

    builder.Property(m => m.Title)
        .IsRequired()
        .HasMaxLength(200);

    builder.Property(m => m.Description)
        .IsRequired()
        .HasMaxLength(2000);

    builder.Property(m => m.DurationMinutes)
        .IsRequired();

    builder.Property(m => m.Genre)
        .IsRequired()
        .HasMaxLength(100);

    builder.Property(m => m.PosterUrl)
        .HasMaxLength(500);

    builder.HasMany(m => m.Showtimes)
        .WithOne(s => s.Movie)
        .HasForeignKey(s => s.MovieId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.Navigation(m => m.Showtimes)
        .UsePropertyAccessMode(PropertyAccessMode.Field);
  }
}
