using HotelBooking.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.API.Domain.EntityConfigurations;

public sealed class HotelConfiguration
    : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.HasKey(h => h.Id);

        builder.Property(h => h.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(h => h.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(h => h.Address)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(h => h.City)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(h => h.Country)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(h => h.StarRating)
            .HasPrecision(2, 1);

        builder.Property(h => h.Phone)
            .HasMaxLength(20);

        builder.Property(h => h.Email)
            .HasMaxLength(200);

        builder.Property(h => h.Website)
            .HasMaxLength(500);

        builder.Property(h => h.ImageUrl)
            .HasMaxLength(1000);

        builder.Property(h => h.Latitude)
            .HasPrecision(10, 7);

        builder.Property(h => h.Longitude)
            .HasPrecision(10, 7);
    }
}
