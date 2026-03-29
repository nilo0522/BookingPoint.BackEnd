using HotelBooking.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.API.Domain.EntityConfigurations;

public class SocialLinkConfiguration : IEntityTypeConfiguration<SocialLink>
{
    public void Configure(EntityTypeBuilder<SocialLink> builder)
    {
        builder.ToTable("SocialLinks");

        builder.Property(x => x.Platform).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Url).HasMaxLength(500).IsRequired();

        builder.HasIndex(x => x.SortOrder);
    }
}
