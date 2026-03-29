using HotelBooking.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.API.Domain.EntityConfigurations;

public class HeroSlideConfiguration : IEntityTypeConfiguration<HeroSlide>
{
    public void Configure(EntityTypeBuilder<HeroSlide> builder)
    {
        builder.ToTable("HeroSlides");

        builder.Property(x => x.ImageUrl).HasMaxLength(500).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(200);
        builder.Property(x => x.Subtitle).HasMaxLength(500);
        builder.Property(x => x.CtaText).HasMaxLength(100);
        builder.Property(x => x.CtaLink).HasMaxLength(500);

        builder.HasIndex(x => x.SortOrder);
    }
}
