using HotelBooking.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.API.Domain.EntityConfigurations;

public sealed class CompanyFolioTransactionConfiguration
    : IEntityTypeConfiguration<CompanyFolioTransaction>
{
    public void Configure(EntityTypeBuilder<CompanyFolioTransaction> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.RoomName)
            .HasMaxLength(100);

        builder.Property(t => t.BillingArrangement)
            .HasMaxLength(500);

        builder.Property(t => t.Remarks)
            .HasMaxLength(1000);

        // Money fields
        builder.Property(t => t.LessDeposit).HasPrecision(10, 2);
        builder.Property(t => t.IncidentalFee).HasPrecision(10, 2);
        builder.Property(t => t.Subtotal).HasPrecision(10, 2);
        builder.Property(t => t.ServiceCharge).HasPrecision(10, 2);
        builder.Property(t => t.VatAmount).HasPrecision(10, 2);
        builder.Property(t => t.Total).HasPrecision(10, 2);
        builder.Property(t => t.AmountPayable).HasPrecision(10, 2);

        // Indexes
        builder.HasIndex(t => t.CompanyFolioId);
        builder.HasIndex(t => new { t.CompanyFolioId, t.TransactionNumber }).IsUnique();

        // Items under this transaction
        builder.HasMany(t => t.Items)
            .WithOne(i => i.Transaction)
            .HasForeignKey(i => i.CompanyFolioTransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Parent folio
        builder.HasOne(t => t.CompanyFolio)
            .WithMany(f => f.Transactions)
            .HasForeignKey(t => t.CompanyFolioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
