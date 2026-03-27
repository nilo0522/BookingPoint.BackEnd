namespace HotelBooking.API.Domain.Entities;

public sealed class RoomAmenity
{
    public int RoomId { get; set; }
    public int AmenityId { get; set; }

    // Navigation
    public Room Room { get; set; } = null!;
    public Amenity Amenity { get; set; } = null!;
}
