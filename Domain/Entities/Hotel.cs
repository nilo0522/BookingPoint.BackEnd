namespace HotelBooking.API.Domain.Entities;

public sealed class Hotel : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public decimal StarRating { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? ImageUrl { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    // Navigation
    public ICollection<Room> Rooms { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
