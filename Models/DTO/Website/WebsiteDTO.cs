namespace HotelBooking.API.Models.DTO.Website;

/* ──── WebsiteSetting DTOs ──── */

public sealed class UpdateWebsiteSettingsDTO
{
    public string HotelName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? LogoUrl { get; set; }
    public string? SecondaryLogoUrl { get; set; }
}

public sealed class WebsiteSettingsDTO
{
    public int Id { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? LogoUrl { get; set; }
    public string? SecondaryLogoUrl { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}

/* ──── HeroSlide DTOs ──── */

public sealed class CreateHeroSlideDTO
{
    public string ImageUrl { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? Subtitle { get; set; }
    public string? CtaText { get; set; }
    public string? CtaLink { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
}

public sealed class UpdateHeroSlideDTO
{
    public string ImageUrl { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? Subtitle { get; set; }
    public string? CtaText { get; set; }
    public string? CtaLink { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}

public sealed class HeroSlideDTO
{
    public int Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? Subtitle { get; set; }
    public string? CtaText { get; set; }
    public string? CtaLink { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}

/* ──── Promotion DTOs ──── */

public sealed class CreatePromotionDTO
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

public sealed class UpdatePromotionDTO
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? Tag { get; set; }
    public string? CtaText { get; set; }
    public string? CtaLink { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset? StartDate { get; set; }
    public DateTimeOffset? EndDate { get; set; }
}

public sealed class PromotionDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? Tag { get; set; }
    public string? CtaText { get; set; }
    public string? CtaLink { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset? StartDate { get; set; }
    public DateTimeOffset? EndDate { get; set; }
}

/* ──── ServiceItem DTOs ──── */

public sealed class CreateServiceItemDTO
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconName { get; set; }
    public string? ImageUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class UpdateServiceItemDTO
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconName { get; set; }
    public string? ImageUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
}

public sealed class ServiceItemDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconName { get; set; }
    public string? ImageUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
}

/* ──── SocialLink DTOs ──── */

public sealed class CreateSocialLinkDTO
{
    public string Platform { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
}

public sealed class UpdateSocialLinkDTO
{
    public string Platform { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}

public sealed class SocialLinkDTO
{
    public int Id { get; set; }
    public string Platform { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}

/* ──── FeaturedRoom DTOs ──── */

public sealed class CreateFeaturedRoomDTO
{
    public int RoomId { get; set; }
    public int SortOrder { get; set; }
}

public sealed class FeaturedRoomDTO
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public string? RoomTypeName { get; set; }
    public decimal BasePrice { get; set; }
    public string? ImageUrl { get; set; }
    public int SortOrder { get; set; }
}

/* ──── Aggregated public DTO ──── */

public sealed class WebsiteContentDTO
{
    public WebsiteSettingsDTO? Settings { get; set; }
    public List<HeroSlideDTO> HeroSlides { get; set; } = [];
    public List<PromotionDTO> Promotions { get; set; } = [];
    public List<FeaturedRoomDTO> FeaturedRooms { get; set; } = [];
    public List<ServiceItemDTO> Services { get; set; } = [];
    public List<SocialLinkDTO> SocialLinks { get; set; } = [];
}
