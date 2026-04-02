namespace HotelBooking.API.Domain.Entities;

public sealed class CompanyFolioTransaction : BaseEntity
{
    public int CompanyFolioId { get; set; }

    /// <summary>Sequential number within the folio, e.g. 1, 2, 3…</summary>
    public int TransactionNumber { get; set; }

    public DateTimeOffset? CheckInDate { get; set; }
    public DateTimeOffset? CheckOutDate { get; set; }

    public string? RoomName { get; set; }

    /// <summary>Number of guests for this transaction (optional)</summary>
    public int? NumberOfGuests { get; set; }

    public string? BillingArrangement { get; set; }
    public string? Remarks { get; set; }

    // Financial adjustments (per-transaction)
    public decimal LessDeposit { get; set; }
    public decimal IncidentalFee { get; set; }

    // Server-computed totals
    public decimal Subtotal { get; set; }
    public decimal ServiceCharge { get; set; }
    public decimal VatAmount { get; set; }
    public decimal Total { get; set; }
    public decimal AmountPayable { get; set; }

    // Navigation
    public CompanyFolio CompanyFolio { get; set; } = null!;
    public ICollection<CompanyFolioItem> Items { get; set; } = [];
}
