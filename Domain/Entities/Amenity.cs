namespace HotelBooking.API.Domain.Entities;

public sealed class Amenity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Icon { get; set; }

    // Navigation
    public ICollection<RoomAmenity> RoomAmenities { get; set; } = [];
}
