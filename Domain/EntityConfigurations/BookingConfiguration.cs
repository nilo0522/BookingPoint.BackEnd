using HotelBooking.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.API.Domain.EntityConfigurations;

public sealed class BookingConfiguration
    : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.TotalPrice)
            .HasPrecision(10, 2);

        builder.Property(b => b.SpecialRequests)
            .HasMaxLength(1000);

        // Guest information
        builder.Property(b => b.GuestSalutation)
            .HasMaxLength(20);

        builder.Property(b => b.GuestFirstName)
            .HasMaxLength(100);

        builder.Property(b => b.GuestLastName)
            .HasMaxLength(100);

        builder.Property(b => b.GuestGender)
            .HasMaxLength(20);

        builder.Property(b => b.GuestNationality)
            .HasMaxLength(100);

        builder.Property(b => b.GuestEmail)
            .HasMaxLength(200);

        builder.Property(b => b.GuestPhone)
            .HasMaxLength(50);

        builder.Property(b => b.GuestAddress)
            .HasMaxLength(500);

        builder.Property(b => b.GuestName)
            .HasMaxLength(200);

        builder.HasOne(b => b.Room)
            .WithMany(r => r.Bookings)
            .HasForeignKey(b => b.RoomId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.RoomType)
            .WithMany()
            .HasForeignKey(b => b.RoomTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.User)
            .WithMany()
            .HasForeignKey(b => b.UserId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
