namespace HotelBooking.API.Models.DTO.Bookings;

public sealed class BookingInvoiceDTO
{
    public int BookingId { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public string? GuestEmail { get; set; }
    public string? GuestPhone { get; set; }
    public string? GuestAddress { get; set; }

    // Room details
    public string RoomName { get; set; } = string.Empty;
    public string? RoomTypeName { get; set; }

    // Stay details
    public DateTimeOffset CheckIn { get; set; }
    public DateTimeOffset CheckOut { get; set; }
    public int Nights { get; set; }
    public int GuestCount { get; set; }
    public decimal PricePerNight { get; set; }
    public decimal TotalPrice { get; set; }
    public string? SpecialRequests { get; set; }

    // Payment info
    public string BookingStatus { get; set; } = string.Empty;
    public string? PaymentStatus { get; set; }
    public string? PaymentMethod { get; set; }
    public DateTimeOffset? PaidAt { get; set; }
    public string? TransactionId { get; set; }

    // Hotel info
    public string? HotelName { get; set; }
    public string? HotelAddress { get; set; }
    public string? HotelPhone { get; set; }
    public string? HotelEmail { get; set; }
    public string? HotelLogoUrl { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
