namespace HotelBooking.API.Domain.Entities;

public sealed class Review : BaseEntity
{
    public int BookingId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int HotelId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }

    // Navigation
    public Booking Booking { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public Hotel Hotel { get; set; } = null!;
}
