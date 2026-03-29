using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Website;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Website;

public record GetAllHeroSlidesQuery : IRequest<CommandResult<List<HeroSlideDTO>>>;

public class GetAllHeroSlidesQueryHandler
    : IRequestHandler<GetAllHeroSlidesQuery, CommandResult<List<HeroSlideDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllHeroSlidesQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<List<HeroSlideDTO>>> Handle(
        GetAllHeroSlidesQuery request,
        CancellationToken cancellationToken)
    {
        var slides = await _context.HeroSlides
            .AsNoTracking()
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

        return new CommandResult<List<HeroSlideDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = slides
        };
    }
}
