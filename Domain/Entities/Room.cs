using HotelBooking.API.Domain.Enums;

namespace HotelBooking.API.Domain.Entities;

public sealed class Room : BaseEntity
{
    public int HotelId { get; set; }
    public int RoomTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PricePerNight { get; set; }
    public int MaxGuests { get; set; }
    public RoomStatus Status { get; set; } = RoomStatus.Available;
    public string? BedSize { get; set; }
    public string? RoomSize { get; set; }
    public string? Floor { get; set; }
    public string? Inclusions { get; set; }

    // Navigation
    public Hotel Hotel { get; set; } = null!;
    public RoomType RoomType { get; set; } = null!;
    public ICollection<RoomImage> Images { get; set; } = [];
    public ICollection<RoomAmenity> RoomAmenities { get; set; } = [];
    public ICollection<Booking> Bookings { get; set; } = [];
}
