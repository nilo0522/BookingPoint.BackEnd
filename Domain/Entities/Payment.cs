using HotelBooking.API.Domain.Enums;

namespace HotelBooking.API.Domain.Entities;

public sealed class Payment : BaseEntity
{
    public int BookingId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "PHP";
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string? PaymentMethod { get; set; }
    public string? TransactionId { get; set; }
    public string? ExternalTransactionId { get; set; }
    public string? RedirectUrl { get; set; }
    public string? OperationId { get; set; }
    public string? ProviderStatus { get; set; }
    public DateTimeOffset? PaidAt { get; set; }

    // Navigation
    public Booking Booking { get; set; } = null!;
}
