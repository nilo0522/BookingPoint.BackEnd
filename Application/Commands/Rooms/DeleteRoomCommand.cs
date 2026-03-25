using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Services;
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

    public DeleteRoomCommandHandler(AppDbContext context)
    {
        _context = context;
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
                (b.Status == Domain.Enums.BookingStatus.Pending ||
                 b.Status == Domain.Enums.BookingStatus.Confirmed ||
                 b.Status == Domain.Enums.BookingStatus.CheckedIn),
                cancellationToken);

        if (hasActiveBookings)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.Conflict,
                Errors = ["Cannot delete room with active bookings."]
            };
        }

        // Soft delete via SaveChangesAsync interceptor
        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync(cancellationToken);

        return new CommandResult<bool>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Room deleted successfully.",
            Response = true
        };
    }
}
