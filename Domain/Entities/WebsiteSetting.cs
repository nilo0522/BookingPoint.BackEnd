namespace HotelBooking.API.Domain.Entities;

public sealed class WebsiteSetting : BaseEntity
{
    public string HotelName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? LogoUrl { get; set; }
    public string? SecondaryLogoUrl { get; set; }
}
