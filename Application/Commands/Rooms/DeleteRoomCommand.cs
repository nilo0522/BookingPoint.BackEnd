using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Rooms;

public record DeleteRoomCommand(int Id)
    : IRequest<CommandResult<bool>>;

public class DeleteRoomCommandHandler
    : IRequestHandler<DeleteRoomCommand, CommandResult<bool>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public DeleteRoomCommandHandler(AppDbContext context, IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<bool>> Handle(
        DeleteRoomCommand request,
        CancellationToken cancellationToken)
    {
        var room = await _context.Rooms
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

        if (room is null)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Room not found."]
            };
        }

        var hasActiveBookings = await _context.Bookings
            .AnyAsync(b =>
                b.RoomId == request.Id &&
                (b.Status == BookingStatus.Pending ||
                 b.Status == BookingStatus.Confirmed ||
                 b.Status == BookingStatus.CheckedIn),
                cancellationToken);

        if (hasActiveBookings)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.Conflict,
                Errors = ["Cannot delete room with active bookings."]
            };
        }

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.RoomDeleted,
            nameof(Room),
            request.Id);

        return new CommandResult<bool>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Room deleted successfully.",
            Response = true
        };
    }
}
