using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Rooms;

public record DeleteRoomTypeCommand(int Id) : IRequest<CommandResult<bool>>;

public class DeleteRoomTypeCommandHandler
    : IRequestHandler<DeleteRoomTypeCommand, CommandResult<bool>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;
    private readonly ILogger<DeleteRoomTypeCommandHandler> _logger;

    public DeleteRoomTypeCommandHandler(
        AppDbContext context,
        IAuditService audit,
        ILogger<DeleteRoomTypeCommandHandler> logger)
    {
        _context = context;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<bool>> Handle(
        DeleteRoomTypeCommand request,
        CancellationToken cancellationToken)
    {
        var roomType = await _context.RoomTypes
            .FirstOrDefaultAsync(rt => rt.Id == request.Id, cancellationToken);

        if (roomType is null)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Room type not found."]
            };
        }

        // Prevent deletion if rooms are assigned
        var hasRooms = await _context.Rooms
            .AnyAsync(r => r.RoomTypeId == request.Id, cancellationToken);

        if (hasRooms)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["Cannot delete room type that has rooms assigned."]
            };
        }

        _context.RoomTypes.Remove(roomType);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("RoomType #{Id} deleted", request.Id);

        await _audit.LogAsync(
            AuditActionType.RoomTypeDeleted,
            nameof(Domain.Entities.RoomType),
            request.Id);

        return new CommandResult<bool>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Room type deleted successfully.",
            Response = true
        };
    }
}
