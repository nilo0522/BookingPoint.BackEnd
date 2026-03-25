namespace HotelBooking.API.Domain.Entities;

public sealed class RoomType : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Navigation
    public ICollection<Room> Rooms { get; set; } = [];
}
