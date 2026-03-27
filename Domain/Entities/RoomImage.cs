namespace HotelBooking.API.Domain.Entities;

public sealed class RoomImage : BaseEntity
{
    public int RoomId { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int SortOrder { get; set; }
    public bool IsPrimary { get; set; }

    // Navigation
    public Room Room { get; set; } = null!;
}
