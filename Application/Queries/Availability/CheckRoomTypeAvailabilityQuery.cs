using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Availability;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Availability;

public record CheckRoomTypeAvailabilityQuery(
    int RoomTypeId,
    DateTimeOffset CheckInDate,
    DateTimeOffset CheckOutDate
) : IRequest<CommandResult<RoomTypeAvailabilityDTO>>;

public class CheckRoomTypeAvailabilityQueryHandler
    : IRequestHandler<CheckRoomTypeAvailabilityQuery, CommandResult<RoomTypeAvailabilityDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public CheckRoomTypeAvailabilityQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<RoomTypeAvailabilityDTO>> Handle(
        CheckRoomTypeAvailabilityQuery request,
        CancellationToken cancellationToken)
    {
        var roomType = await _context.RoomTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(rt => rt.Id == request.RoomTypeId, cancellationToken);

        if (roomType is null)
        {
            return new CommandResult<RoomTypeAvailabilityDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Room type not found."]
            };
        }

        var allRoomIds = await _context.Rooms
            .AsNoTracking()
            .Where(r => r.RoomTypeId == request.RoomTypeId && r.Status == RoomStatus.Available)
            .Select(r => r.Id)
            .ToListAsync(cancellationToken);

        var bookedRoomIds = await _context.Bookings
            .AsNoTracking()
            .Where(b =>
                b.RoomId != null &&
                allRoomIds.Contains(b.RoomId.Value) &&
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.CheckedOut &&
                b.CheckIn < request.CheckOutDate &&
                b.CheckOut > request.CheckInDate)
            .Select(b => b.RoomId!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);

        var unassignedOverlapping = await _context.Bookings
            .AsNoTracking()
            .CountAsync(b =>
                b.RoomId == null &&
                b.RoomTypeId == request.RoomTypeId &&
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.CheckedOut &&
                b.CheckIn < request.CheckOutDate &&
                b.CheckOut > request.CheckInDate,
                cancellationToken);

        var maintenanceBlockedIds = await _context.MaintenanceRequests
            .AsNoTracking()
            .Where(m =>
                allRoomIds.Contains(m.RoomId) &&
                m.IsBlockingRoom &&
                m.Status != MaintenanceStatus.Cancelled &&
                m.Status != MaintenanceStatus.Completed &&
                m.BlockStart < request.CheckOutDate &&
                m.BlockEnd > request.CheckInDate)
            .Select(m => m.RoomId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var unavailableCount = bookedRoomIds
            .Union(maintenanceBlockedIds)
            .Distinct()
            .Count();

        var available = allRoomIds.Count - unavailableCount - unassignedOverlapping;

        return new CommandResult<RoomTypeAvailabilityDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Response = new RoomTypeAvailabilityDTO(
                request.RoomTypeId,
                roomType.Name,
                allRoomIds.Count,
                Math.Max(available, 0))
        };
    }
}
