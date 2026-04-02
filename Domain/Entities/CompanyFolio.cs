namespace HotelBooking.API.Domain.Entities;

public sealed class CompanyFolio : BaseEntity
{
    public string FolioNumber { get; set; } = string.Empty;
    public string GuestName { get; set; } = string.Empty;
    public int NumberOfGuests { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public string? Address { get; set; }
    public string? BillingArrangement { get; set; }
    public string? Remarks { get; set; }

    // Financial totals (server-computed from items + adjustments)
    public decimal Subtotal { get; set; }
    public decimal ServiceCharge { get; set; }
    public decimal VatAmount { get; set; }
    public decimal Total { get; set; }
    public decimal LessDeposit { get; set; }
    public decimal IncidentalFee { get; set; }
    public decimal AmountPayable { get; set; }

    // Ownership
    public string? CreatedByUserId { get; set; }

    // Navigation
    public ApplicationUser? CreatedByUser { get; set; }
    public ICollection<CompanyFolioTransaction> Transactions { get; set; } = [];
    public ICollection<CompanyFolioItem> Items { get; set; } = [];
}
