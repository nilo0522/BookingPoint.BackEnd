using HotelBooking.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.API.Domain.EntityConfigurations;

public class WebsiteSettingConfiguration : IEntityTypeConfiguration<WebsiteSetting>
{
    public void Configure(EntityTypeBuilder<WebsiteSetting> builder)
    {
        builder.ToTable("WebsiteSettings");

        builder.Property(x => x.HotelName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.Address).HasMaxLength(500);
        builder.Property(x => x.ContactNumber).HasMaxLength(50);
        builder.Property(x => x.Email).HasMaxLength(200);
        builder.Property(x => x.LogoUrl).HasMaxLength(500);
        builder.Property(x => x.SecondaryLogoUrl).HasMaxLength(500);
    }
}
