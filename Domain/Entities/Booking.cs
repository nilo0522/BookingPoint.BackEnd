using HotelBooking.API.Domain.Enums;

namespace HotelBooking.API.Domain.Entities;

public sealed class Booking : BaseEntity
{
    public int? RoomId { get; set; }
    public int RoomTypeId { get; set; }
    public string? UserId { get; set; }
    public DateTimeOffset CheckIn { get; set; }
    public DateTimeOffset CheckOut { get; set; }
    public int GuestCount { get; set; }
    public decimal TotalPrice { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public string? SpecialRequests { get; set; }

    // Guest information
    public string? GuestSalutation { get; set; }
    public string? GuestFirstName { get; set; }
    public string? GuestLastName { get; set; }
    public string? GuestGender { get; set; }
    public DateTimeOffset? GuestBirthdate { get; set; }
    public string? GuestNationality { get; set; }
    public string? GuestEmail { get; set; }
    public string? GuestPhone { get; set; }
    public string? GuestAddress { get; set; }
    public TimeSpan? EstimatedArrivalTime { get; set; }

    // Legacy offline booking field (kept for migration compatibility)
    public string? GuestName { get; set; }

    // Navigation
    public Room? Room { get; set; }
    public RoomType RoomType { get; set; } = null!;
    public ApplicationUser? User { get; set; }
    public Payment? Payment { get; set; }
    public Review? Review { get; set; }
}
