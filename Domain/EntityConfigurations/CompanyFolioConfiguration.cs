using HotelBooking.API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelBooking.API.Domain.EntityConfigurations;

public sealed class CompanyFolioConfiguration
    : IEntityTypeConfiguration<CompanyFolio>
{
    public void Configure(EntityTypeBuilder<CompanyFolio> builder)
    {
        builder.HasKey(f => f.Id);

        builder.Property(f => f.FolioNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(f => f.GuestName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(f => f.CompanyName)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(f => f.ContactNumber)
            .HasMaxLength(50);

        builder.Property(f => f.Address)
            .HasMaxLength(500);

        builder.Property(f => f.BillingArrangement)
            .HasMaxLength(500);

        builder.Property(f => f.Remarks)
            .HasMaxLength(1000);

        // Money fields
        builder.Property(f => f.Subtotal).HasPrecision(10, 2);
        builder.Property(f => f.ServiceCharge).HasPrecision(10, 2);
        builder.Property(f => f.VatAmount).HasPrecision(10, 2);
        builder.Property(f => f.Total).HasPrecision(10, 2);
        builder.Property(f => f.LessDeposit).HasPrecision(10, 2);
        builder.Property(f => f.IncidentalFee).HasPrecision(10, 2);
        builder.Property(f => f.AmountPayable).HasPrecision(10, 2);

        builder.Property(f => f.CreatedByUserId)
            .HasMaxLength(450);

        // Indexes
        builder.HasIndex(f => f.FolioNumber).IsUnique();
        builder.HasIndex(f => f.CreatedAt);
        builder.HasIndex(f => f.CompanyName);

        // Relationships
        builder.HasMany(f => f.Transactions)
            .WithOne(t => t.CompanyFolio)
            .HasForeignKey(t => t.CompanyFolioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(f => f.CreatedByUser)
            .WithMany()
            .HasForeignKey(f => f.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
