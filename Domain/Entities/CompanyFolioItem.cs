namespace HotelBooking.API.Domain.Entities;

public sealed class CompanyFolioItem : BaseEntity
{
    public int CompanyFolioId { get; set; }
    public int CompanyFolioTransactionId { get; set; }
    public DateTimeOffset ChargeDate { get; set; }
    public string ChargeDescription { get; set; } = string.Empty;
    public string? ReferenceNumber { get; set; }
    public decimal Amount { get; set; }
    public int SortOrder { get; set; }

    // Navigation
    public CompanyFolio CompanyFolio { get; set; } = null!;
    public CompanyFolioTransaction Transaction { get; set; } = null!;
}
