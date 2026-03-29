using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Website;

public record DeletePromotionCommand(int Id) : IRequest<CommandResult<bool>>;

public class DeletePromotionCommandHandler
    : IRequestHandler<DeletePromotionCommand, CommandResult<bool>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public DeletePromotionCommandHandler(
        AppDbContext context,
        IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<bool>> Handle(
        DeletePromotionCommand request,
        CancellationToken cancellationToken)
    {
        var promotion = await _context.Promotions
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (promotion is null)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Promotion not found."]
            };
        }

        _context.Promotions.Remove(promotion);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.PromotionDeleted,
            nameof(Promotion),
            request.Id);

        return new CommandResult<bool>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Promotion deleted successfully.",
            Response = true
        };
    }
}
