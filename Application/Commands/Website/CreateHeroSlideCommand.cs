using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Website;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;

namespace HotelBooking.API.Application.Commands.Website;

public record CreateHeroSlideCommand(CreateHeroSlideDTO Slide)
    : IRequest<CommandResult<HeroSlideDTO>>;

public class CreateHeroSlideCommandHandler
    : IRequestHandler<CreateHeroSlideCommand, CommandResult<HeroSlideDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public CreateHeroSlideCommandHandler(
        AppDbContext context,
        IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<HeroSlideDTO>> Handle(
        CreateHeroSlideCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Slide;

        var slide = new HeroSlide
        {
            ImageUrl = dto.ImageUrl.Trim(),
            Title = dto.Title?.Trim(),
            Subtitle = dto.Subtitle?.Trim(),
            CtaText = dto.CtaText?.Trim(),
            CtaLink = dto.CtaLink?.Trim(),
            IsActive = dto.IsActive,
            SortOrder = dto.SortOrder,
        };

        _context.HeroSlides.Add(slide);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.HeroSlideCreated,
            nameof(HeroSlide),
            slide.Id);

        return new CommandResult<HeroSlideDTO>
        {
            StatusCode = HttpStatusCode.Created,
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
