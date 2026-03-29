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

public record UpdatePromotionCommand(int Id, UpdatePromotionDTO Promotion)
    : IRequest<CommandResult<PromotionDTO>>;

public class UpdatePromotionCommandHandler
    : IRequestHandler<UpdatePromotionCommand, CommandResult<PromotionDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public UpdatePromotionCommandHandler(
        AppDbContext context,
        IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<PromotionDTO>> Handle(
        UpdatePromotionCommand request,
        CancellationToken cancellationToken)
    {
        var promotion = await _context.Promotions
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (promotion is null)
        {
            return new CommandResult<PromotionDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Promotion not found."]
            };
        }

        var dto = request.Promotion;
        promotion.Title = dto.Title.Trim();
        promotion.Description = dto.Description?.Trim();
        promotion.ImageUrl = dto.ImageUrl?.Trim();
        promotion.Tag = dto.Tag?.Trim();
        promotion.CtaText = dto.CtaText?.Trim();
        promotion.CtaLink = dto.CtaLink?.Trim();
        promotion.IsActive = dto.IsActive;
        promotion.StartDate = dto.StartDate;
        promotion.EndDate = dto.EndDate;

        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.PromotionUpdated,
            nameof(Promotion),
            promotion.Id);

        return new CommandResult<PromotionDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Promotion updated successfully.",
            Response = new PromotionDTO
            {
                Id = promotion.Id,
                Title = promotion.Title,
                Description = promotion.Description,
                ImageUrl = promotion.ImageUrl,
                Tag = promotion.Tag,
                CtaText = promotion.CtaText,
                CtaLink = promotion.CtaLink,
                IsActive = promotion.IsActive,
                StartDate = promotion.StartDate,
                EndDate = promotion.EndDate,
            }
        };
    }
}
