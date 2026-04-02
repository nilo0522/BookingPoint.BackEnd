namespace HotelBooking.API.Models.DTO.CompanyFolios;

/* ──── Input DTOs ──── */

public sealed class CreateCompanyFolioDTO
{
    public string GuestName { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public string? Address { get; set; }
}

public sealed class UpdateCompanyFolioDTO
{
    public string GuestName { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public string? Address { get; set; }
}

public sealed class CompanyFolioItemInputDTO
{
    public DateTimeOffset ChargeDate { get; set; }
    public string ChargeDescription { get; set; } = string.Empty;
    public string? ReferenceNumber { get; set; }
    public decimal Amount { get; set; }
    public int SortOrder { get; set; }
}

/* ──── Output DTOs ──── */

public sealed class CompanyFolioDTO
{
    public int Id { get; set; }
    public string FolioNumber { get; set; } = string.Empty;
    public string GuestName { get; set; } = string.Empty;
    public int NumberOfGuests { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Total { get; set; }
    public decimal AmountPayable { get; set; }
    public int TransactionCount { get; set; }
    public string? CreatedByName { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed class CompanyFolioDetailDTO
{
    public int Id { get; set; }
    public string FolioNumber { get; set; } = string.Empty;
    public string GuestName { get; set; } = string.Empty;
    public int NumberOfGuests { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public string? Address { get; set; }
    public string? BillingArrangement { get; set; }
    public string? Remarks { get; set; }
    public decimal Subtotal { get; set; }
    public decimal ServiceCharge { get; set; }
    public decimal VatAmount { get; set; }
    public decimal Total { get; set; }
    public decimal LessDeposit { get; set; }
    public decimal IncidentalFee { get; set; }
    public decimal AmountPayable { get; set; }
    public string? CreatedByUserId { get; set; }
    public string? CreatedByName { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public List<CompanyFolioItemDTO> Items { get; set; } = [];
}

public sealed class CompanyFolioItemDTO
{
    public int Id { get; set; }
    public DateTimeOffset ChargeDate { get; set; }
    public string ChargeDescription { get; set; } = string.Empty;
    public string? ReferenceNumber { get; set; }
    public decimal Amount { get; set; }
    public int SortOrder { get; set; }
}

/* ──── Transaction DTOs ──── */

public sealed class CreateCompanyFolioTransactionDTO
{
    public DateTimeOffset? CheckInDate { get; set; }
    public DateTimeOffset? CheckOutDate { get; set; }
    public int? NumberOfGuests { get; set; }
    public string? RoomName { get; set; }
    public string? BillingArrangement { get; set; }
    public string? Remarks { get; set; }
    public decimal LessDeposit { get; set; }
    public decimal IncidentalFee { get; set; }
    public List<CompanyFolioItemInputDTO> Items { get; set; } = [];
}

public sealed class UpdateCompanyFolioTransactionDTO
{
    public DateTimeOffset? CheckInDate { get; set; }
    public DateTimeOffset? CheckOutDate { get; set; }
    public int? NumberOfGuests { get; set; }
    public string? RoomName { get; set; }
    public string? BillingArrangement { get; set; }
    public string? Remarks { get; set; }
    public decimal LessDeposit { get; set; }
    public decimal IncidentalFee { get; set; }
    public List<CompanyFolioItemInputDTO> Items { get; set; } = [];
}

public sealed class CompanyFolioTransactionDTO
{
    public int Id { get; set; }
    public int CompanyFolioId { get; set; }
    public int TransactionNumber { get; set; }
    public DateTimeOffset? CheckInDate { get; set; }
    public DateTimeOffset? CheckOutDate { get; set; }
    public int? NumberOfGuests { get; set; }
    public string? RoomName { get; set; }
    public string? BillingArrangement { get; set; }
    public string? Remarks { get; set; }
    public decimal LessDeposit { get; set; }
    public decimal IncidentalFee { get; set; }
    public decimal Subtotal { get; set; }
    public decimal ServiceCharge { get; set; }
    public decimal VatAmount { get; set; }
    public decimal Total { get; set; }
    public decimal AmountPayable { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public List<CompanyFolioItemDTO> Items { get; set; } = [];
}
