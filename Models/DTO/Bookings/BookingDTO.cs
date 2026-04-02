namespace HotelBooking.API.Models.DTO.Bookings;

public sealed class CreateBookingDTO
{
    public int RoomTypeId { get; set; }
    public DateTimeOffset CheckInDate { get; set; }
    public DateTimeOffset CheckOutDate { get; set; }
    public int GuestCount { get; set; }
    public string? SpecialRequests { get; set; }

    // Guest information (required when not authenticated)
    public string? GuestSalutation { get; set; }
    public string? GuestFirstName { get; set; }
    public string? GuestLastName { get; set; }
    public string? GuestGender { get; set; }
    public DateTimeOffset? GuestBirthdate { get; set; }
    public string? GuestNationality { get; set; }
    public string? GuestEmail { get; set; }
    public string? GuestPhone { get; set; }
    public string? GuestAddress { get; set; }
    public string? EstimatedArrivalTime { get; set; }

    // Optional account creation
    public bool CreateAccount { get; set; }
    public string? Password { get; set; }
}

public sealed class CreateOfflineBookingDTO
{
    public int RoomId { get; set; }
    public int? RoomTypeId { get; set; }
    public DateTimeOffset CheckInDate { get; set; }
    public DateTimeOffset CheckOutDate { get; set; }
    public int GuestCount { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public string? GuestEmail { get; set; }
    public string? GuestPhone { get; set; }
    public string? SpecialRequests { get; set; }
}

public sealed class UpdateBookingStatusDTO
{
    public string Status { get; set; } = string.Empty;
    /// <summary>Required when checking in — the specific room to assign.</summary>
    public int? RoomId { get; set; }
    /// <summary>Optional on check-out — set room to Maintenance instead of Available.</summary>
    public string? RoomStatusAfterCheckout { get; set; }
}

public sealed class BookingDTO
{
    public int Id { get; set; }
    public int? RoomId { get; set; }
    public int RoomTypeId { get; set; }
    public string? RoomName { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public string? RoomImageUrl { get; set; }
    public DateTimeOffset CheckInDate { get; set; }
    public DateTimeOffset CheckOutDate { get; set; }
    public int GuestCount { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? SpecialRequests { get; set; }
    public string? GuestFirstName { get; set; }
    public string? GuestLastName { get; set; }
    public string? GuestEmail { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed class AdminBookingDTO
{
    public int Id { get; set; }
    public int? RoomId { get; set; }
    public int RoomTypeId { get; set; }
    public string? RoomName { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public string? RoomImageUrl { get; set; }
    public string? UserId { get; set; }
    public string? UserEmail { get; set; }
    public string? GuestName { get; set; }
    public string? GuestFirstName { get; set; }
    public string? GuestLastName { get; set; }
    public string? GuestEmail { get; set; }
    public string? GuestPhone { get; set; }
    public DateTimeOffset CheckInDate { get; set; }
    public DateTimeOffset CheckOutDate { get; set; }
    public int GuestCount { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? SpecialRequests { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed class BookingPaymentSummaryDTO
{
    public int Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string? PaymentMethod { get; set; }
    public string? RedirectUrl { get; set; }
    public DateTimeOffset? PaidAt { get; set; }
}

public sealed class BookingDetailDTO
{
    public int Id { get; set; }
    public int? RoomId { get; set; }
    public int RoomTypeId { get; set; }
    public string? RoomName { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public int MaxGuests { get; set; }
    public List<string> RoomImages { get; set; } = [];
    public string? GuestSalutation { get; set; }
    public string? GuestFirstName { get; set; }
    public string? GuestLastName { get; set; }
    public string? GuestEmail { get; set; }
    public string? GuestPhone { get; set; }
    public DateTimeOffset CheckInDate { get; set; }
    public DateTimeOffset CheckOutDate { get; set; }
    public int Nights { get; set; }
    public int GuestCount { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool CanCancel { get; set; }
    public string? SpecialRequests { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public BookingPaymentSummaryDTO? Payment { get; set; }
}

public sealed class StaffBookingDetailDTO
{
    public int Id { get; set; }
    public int? RoomId { get; set; }
    public int RoomTypeId { get; set; }
    public string? RoomName { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public int MaxGuests { get; set; }
    public List<string> RoomImages { get; set; } = [];
    public string? UserId { get; set; }
    public string? UserEmail { get; set; }
    public string? UserName { get; set; }
    public string? GuestName { get; set; }
    public string? GuestFirstName { get; set; }
    public string? GuestLastName { get; set; }
    public string? GuestSalutation { get; set; }
    public string? GuestGender { get; set; }
    public DateTimeOffset? GuestBirthdate { get; set; }
    public string? GuestEmail { get; set; }
    public string? GuestPhone { get; set; }
    public string? GuestNationality { get; set; }
    public string? GuestAddress { get; set; }
    public string? EstimatedArrivalTime { get; set; }
    public DateTimeOffset CheckInDate { get; set; }
    public DateTimeOffset CheckOutDate { get; set; }
    public int Nights { get; set; }
    public int GuestCount { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? SpecialRequests { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public BookingPaymentSummaryDTO? Payment { get; set; }
}
