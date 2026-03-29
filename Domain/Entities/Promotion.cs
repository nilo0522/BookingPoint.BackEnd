namespace HotelBooking.API.Domain.Entities;

public sealed class Promotion : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? Tag { get; set; }
    public string? CtaText { get; set; }
    public string? CtaLink { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset? StartDate { get; set; }
    public DateTimeOffset? EndDate { get; set; }
}
