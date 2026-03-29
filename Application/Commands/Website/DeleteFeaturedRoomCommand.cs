using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Website;

public record DeleteFeaturedRoomCommand(int Id) : IRequest<CommandResult<bool>>;

public class DeleteFeaturedRoomCommandHandler
    : IRequestHandler<DeleteFeaturedRoomCommand, CommandResult<bool>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public DeleteFeaturedRoomCommandHandler(
        AppDbContext context,
        IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<bool>> Handle(
        DeleteFeaturedRoomCommand request,
        CancellationToken cancellationToken)
    {
        var featured = await _context.FeaturedRooms
            .FirstOrDefaultAsync(f => f.Id == request.Id, cancellationToken);

        if (featured is null)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Featured room not found."]
            };
        }

        _context.FeaturedRooms.Remove(featured);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.FeaturedRoomDeleted,
            nameof(FeaturedRoom),
            request.Id);

        return new CommandResult<bool>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Featured room removed successfully.",
            Response = true
        };
    }
}
