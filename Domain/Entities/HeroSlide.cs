namespace HotelBooking.API.Domain.Entities;

public sealed class HeroSlide : BaseEntity
{
    public string ImageUrl { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? Subtitle { get; set; }
    public string? CtaText { get; set; }
    public string? CtaLink { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
}
