using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Website;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Website;

public record GetAllPromotionsQuery : IRequest<CommandResult<List<PromotionDTO>>>;

public class GetAllPromotionsQueryHandler
    : IRequestHandler<GetAllPromotionsQuery, CommandResult<List<PromotionDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllPromotionsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<List<PromotionDTO>>> Handle(
        GetAllPromotionsQuery request,
        CancellationToken cancellationToken)
    {
        var promotions = await _context.Promotions
            .AsNoTracking()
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

        return new CommandResult<List<PromotionDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = promotions
        };
    }
}
