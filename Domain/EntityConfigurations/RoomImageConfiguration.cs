using HotelBooking.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.API.Domain.EntityConfigurations;

public sealed class RoomImageConfiguration
    : IEntityTypeConfiguration<RoomImage>
{
    public void Configure(EntityTypeBuilder<RoomImage> builder)
    {
        builder.HasKey(ri => ri.Id);

        builder.Property(ri => ri.Url)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(ri => ri.AltText)
            .HasMaxLength(200);

        builder.Property(ri => ri.IsPrimary)
            .HasDefaultValue(false);

        builder.HasOne(ri => ri.Room)
            .WithMany(r => r.Images)
            .HasForeignKey(ri => ri.RoomId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
