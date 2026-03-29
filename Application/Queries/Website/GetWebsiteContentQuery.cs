using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Website;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Website;

public record GetWebsiteContentQuery : IRequest<CommandResult<WebsiteContentDTO>>;

public class GetWebsiteContentQueryHandler
    : IRequestHandler<GetWebsiteContentQuery, CommandResult<WebsiteContentDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetWebsiteContentQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<WebsiteContentDTO>> Handle(
        GetWebsiteContentQuery request,
        CancellationToken cancellationToken)
    {
        var settings = await _context.WebsiteSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        var heroSlides = await _context.HeroSlides
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.SortOrder)
            .Select(s => new HeroSlideDTO
            {
                Id = s.Id,
                ImageUrl = s.ImageUrl,
                Title = s.Title,
                Subtitle = s.Subtitle,
                CtaText = s.CtaText,
                CtaLink = s.CtaLink,
                IsActive = s.IsActive,
                SortOrder = s.SortOrder,
            })
            .ToListAsync(cancellationToken);

        var promotions = await _context.Promotions
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PromotionDTO
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                ImageUrl = p.ImageUrl,
                Tag = p.Tag,
                CtaText = p.CtaText,
                CtaLink = p.CtaLink,
                IsActive = p.IsActive,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
            })
            .ToListAsync(cancellationToken);

        var featuredRooms = await _context.FeaturedRooms
            .AsNoTracking()
            .Include(f => f.Room)
                .ThenInclude(r => r.RoomType)
            .Include(f => f.Room)
                .ThenInclude(r => r.Images)
            .OrderBy(f => f.SortOrder)
            .Select(f => new FeaturedRoomDTO
            {
                Id = f.Id,
                RoomId = f.RoomId,
                RoomName = f.Room.Name,
                RoomTypeName = f.Room.RoomType != null ? f.Room.RoomType.Name : null,
                BasePrice = f.Room.PricePerNight,
                ImageUrl = f.Room.Images.FirstOrDefault() != null
                    ? f.Room.Images.FirstOrDefault()!.Url : null,
                SortOrder = f.SortOrder,
            })
            .ToListAsync(cancellationToken);

        var services = await _context.ServiceItems
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.SortOrder)
            .Select(s => new ServiceItemDTO
            {
                Id = s.Id,
                Title = s.Title,
                Description = s.Description,
                IconName = s.IconName,
                ImageUrl = s.ImageUrl,
                SortOrder = s.SortOrder,
                IsActive = s.IsActive,
            })
            .ToListAsync(cancellationToken);

        var socialLinks = await _context.SocialLinks
            .AsNoTracking()
            .Where(l => l.IsActive)
            .OrderBy(l => l.SortOrder)
            .Select(l => new SocialLinkDTO
            {
                Id = l.Id,
                Platform = l.Platform,
                Url = l.Url,
                IsActive = l.IsActive,
                SortOrder = l.SortOrder,
            })
            .ToListAsync(cancellationToken);

        var content = new WebsiteContentDTO
        {
            Settings = settings is not null ? new WebsiteSettingsDTO
            {
                Id = settings.Id,
                HotelName = settings.HotelName,
                Description = settings.Description,
                Address = settings.Address,
                ContactNumber = settings.ContactNumber,
                Email = settings.Email,
                LogoUrl = settings.LogoUrl,
                SecondaryLogoUrl = settings.SecondaryLogoUrl,
                UpdatedAt = settings.UpdatedAt,
            } : null,
            HeroSlides = heroSlides,
            Promotions = promotions,
            FeaturedRooms = featuredRooms,
            Services = services,
            SocialLinks = socialLinks,
        };

        return new CommandResult<WebsiteContentDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Response = content
        };
    }
}
