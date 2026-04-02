using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Availability;

public sealed record AvailableRoomDTO(int Id, string Name, string? Floor);

public record GetAvailableRoomsForAssignmentQuery(
    int RoomTypeId,
    DateTimeOffset CheckIn,
    DateTimeOffset CheckOut
) : IRequest<CommandResult<List<AvailableRoomDTO>>>;

public class GetAvailableRoomsForAssignmentQueryHandler
    : IRequestHandler<GetAvailableRoomsForAssignmentQuery, CommandResult<List<AvailableRoomDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAvailableRoomsForAssignmentQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<List<AvailableRoomDTO>>> Handle(
        GetAvailableRoomsForAssignmentQuery request,
        CancellationToken cancellationToken)
    {
        var allRooms = _context.Rooms
            .AsNoTracking()
            .Where(r => r.RoomTypeId == request.RoomTypeId && r.Status == RoomStatus.Available);

        var bookedRoomIds = _context.Bookings
            .AsNoTracking()
            .Where(b =>
                b.RoomId != null &&
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.CheckedOut &&
                b.CheckIn < request.CheckOut &&
                b.CheckOut > request.CheckIn)
            .Select(b => b.RoomId!.Value);

        var maintenanceBlockedIds = _context.MaintenanceRequests
            .AsNoTracking()
            .Where(m =>
                m.IsBlockingRoom &&
                m.Status != MaintenanceStatus.Cancelled &&
                m.Status != MaintenanceStatus.Completed &&
                m.BlockStart < request.CheckOut &&
                m.BlockEnd > request.CheckIn)
            .Select(m => m.RoomId);

        var available = await allRooms
            .Where(r =>
                !bookedRoomIds.Contains(r.Id) &&
                !maintenanceBlockedIds.Contains(r.Id))
            .OrderBy(r => r.Name)
            .Select(r => new AvailableRoomDTO(r.Id, r.Name, r.Floor))
            .ToListAsync(cancellationToken);

        return new CommandResult<List<AvailableRoomDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = available
        };
    }
}
