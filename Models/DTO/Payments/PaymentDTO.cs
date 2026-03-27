namespace HotelBooking.API.Models.DTO.Payments;

public sealed class CreatePaymentDTO
{
    public int BookingId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
}

public sealed class PaymentResponseDTO
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string? RedirectUrl { get; set; }
    public string? OperationId { get; set; }
    public string? TransactionId { get; set; }
    public DateTimeOffset? PaidAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
