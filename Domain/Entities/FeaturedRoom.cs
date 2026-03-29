namespace HotelBooking.API.Domain.Entities;

public sealed class FeaturedRoom : BaseEntity
{
    public int RoomId { get; set; }
    public int SortOrder { get; set; }

    // Navigation
    public Room Room { get; set; } = null!;
}
