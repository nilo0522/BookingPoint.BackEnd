using HotelBooking.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.API.Domain.EntityConfigurations;

public class FeaturedRoomConfiguration : IEntityTypeConfiguration<FeaturedRoom>
{
    public void Configure(EntityTypeBuilder<FeaturedRoom> builder)
    {
        builder.ToTable("FeaturedRooms");

        builder.HasOne(x => x.Room)
            .WithMany()
            .HasForeignKey(x => x.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.SortOrder);
        builder.HasIndex(x => x.RoomId).IsUnique();
    }
}
