using HotelBooking.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.API.Domain.EntityConfigurations;

public sealed class CompanyFolioItemConfiguration
    : IEntityTypeConfiguration<CompanyFolioItem>
{
    public void Configure(EntityTypeBuilder<CompanyFolioItem> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.ChargeDescription)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(i => i.ReferenceNumber)
            .HasMaxLength(100);

        builder.Property(i => i.Amount)
            .HasPrecision(10, 2);

        builder.HasIndex(i => i.CompanyFolioId);
        builder.HasIndex(i => i.CompanyFolioTransactionId);

        // Belongs to a transaction (cascade set in TransactionConfiguration)
        // Relationship also maintained via CompanyFolio for direct queries
        builder.HasOne(i => i.CompanyFolio)
            .WithMany(f => f.Items)
            .HasForeignKey(i => i.CompanyFolioId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
