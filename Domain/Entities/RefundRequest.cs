using HotelBooking.API.Domain.Enums;

namespace HotelBooking.API.Domain.Entities;

public sealed class RefundRequest : BaseEntity
{
    public int BookingId { get; set; }
    public int PaymentId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "PHP";
    public RefundStatus Status { get; set; } = RefundStatus.Pending;
    public string? Reason { get; set; }
    public string? AdminNotes { get; set; }
    public string? ProcessedBy { get; set; }
    public DateTimeOffset? ProcessedAt { get; set; }

    // Navigation
    public Booking Booking { get; set; } = null!;
    public Payment Payment { get; set; } = null!;
}
