using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Website;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Website;

public record UpdateHeroSlideCommand(int Id, UpdateHeroSlideDTO Slide)
    : IRequest<CommandResult<HeroSlideDTO>>;

public class UpdateHeroSlideCommandHandler
    : IRequestHandler<UpdateHeroSlideCommand, CommandResult<HeroSlideDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public UpdateHeroSlideCommandHandler(
        AppDbContext context,
        IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<HeroSlideDTO>> Handle(
        UpdateHeroSlideCommand request,
        CancellationToken cancellationToken)
    {
        var slide = await _context.HeroSlides
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (slide is null)
        {
            return new CommandResult<HeroSlideDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Hero slide not found."]
            };
        }

        var dto = request.Slide;
        slide.ImageUrl = dto.ImageUrl.Trim();
        slide.Title = dto.Title?.Trim();
        slide.Subtitle = dto.Subtitle?.Trim();
        slide.CtaText = dto.CtaText?.Trim();
        slide.CtaLink = dto.CtaLink?.Trim();
        slide.IsActive = dto.IsActive;
        slide.SortOrder = dto.SortOrder;

        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.HeroSlideUpdated,
            nameof(HeroSlide),
            slide.Id);

        return new CommandResult<HeroSlideDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Hero slide updated successfully.",
            Response = new HeroSlideDTO
            {
                Id = slide.Id,
                ImageUrl = slide.ImageUrl,
                Title = slide.Title,
                Subtitle = slide.Subtitle,
                CtaText = slide.CtaText,
                CtaLink = slide.CtaLink,
                IsActive = slide.IsActive,
                SortOrder = slide.SortOrder,
            }
        };
    }
}
