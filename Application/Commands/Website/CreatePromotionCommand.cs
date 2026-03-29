using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Website;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;

namespace HotelBooking.API.Application.Commands.Website;

public record CreatePromotionCommand(CreatePromotionDTO Promotion)
    : IRequest<CommandResult<PromotionDTO>>;

public class CreatePromotionCommandHandler
    : IRequestHandler<CreatePromotionCommand, CommandResult<PromotionDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public CreatePromotionCommandHandler(
        AppDbContext context,
        IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<PromotionDTO>> Handle(
        CreatePromotionCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Promotion;

        var promotion = new Promotion
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim(),
            ImageUrl = dto.ImageUrl?.Trim(),
            Tag = dto.Tag?.Trim(),
            CtaText = dto.CtaText?.Trim(),
            CtaLink = dto.CtaLink?.Trim(),
            IsActive = dto.IsActive,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
        };

        _context.Promotions.Add(promotion);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.PromotionCreated,
            nameof(Promotion),
            promotion.Id);

        return new CommandResult<PromotionDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Response = MapToDTO(promotion)
        };
    }

    private static PromotionDTO MapToDTO(Promotion p) => new()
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
    };
}
