using HotelBooking.API.Domain.Enums;

namespace HotelBooking.API.Domain.Entities;

public sealed class Booking : BaseEntity
{
    public int RoomId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTimeOffset CheckIn { get; set; }
    public DateTimeOffset CheckOut { get; set; }
    public int GuestCount { get; set; }
    public decimal TotalPrice { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public string? SpecialRequests { get; set; }

    // Navigation
    public Room Room { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public Payment? Payment { get; set; }
    public Review? Review { get; set; }
}
