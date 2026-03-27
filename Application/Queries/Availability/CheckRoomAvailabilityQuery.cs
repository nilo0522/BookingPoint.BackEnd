using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Availability;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Availability;

public record CheckRoomAvailabilityQuery(
    int RoomId,
    DateTimeOffset CheckInDate,
    DateTimeOffset CheckOutDate
) : IRequest<CommandResult<AvailabilityResultDTO>>;

public class CheckRoomAvailabilityQueryHandler
    : IRequestHandler<CheckRoomAvailabilityQuery, CommandResult<AvailabilityResultDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public CheckRoomAvailabilityQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<AvailabilityResultDTO>> Handle(
        CheckRoomAvailabilityQuery request,
        CancellationToken cancellationToken)
    {
        var roomExists = await _context.Rooms
            .AnyAsync(r => r.Id == request.RoomId, cancellationToken);

        if (!roomExists)
        {
            return new CommandResult<AvailabilityResultDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Room not found."]
            };
        }

        var hasBookingOverlap = await _context.Bookings
            .AnyAsync(b =>
                b.RoomId == request.RoomId &&
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.CheckedOut &&
                b.CheckIn < request.CheckOutDate &&
                b.CheckOut > request.CheckInDate,
                cancellationToken);

        if (hasBookingOverlap)
        {
            return new CommandResult<AvailabilityResultDTO>
            {
                StatusCode = HttpStatusCode.OK,
                Response = new AvailabilityResultDTO(false, "Room is already booked for the selected dates.")
            };
        }

        var hasMaintenanceBlock = await _context.MaintenanceRequests
            .AnyAsync(m =>
                m.RoomId == request.RoomId &&
                m.IsBlockingRoom &&
                m.Status != MaintenanceStatus.Cancelled &&
                m.Status != MaintenanceStatus.Completed &&
                m.BlockStart < request.CheckOutDate &&
                m.BlockEnd > request.CheckInDate,
                cancellationToken);

        if (hasMaintenanceBlock)
        {
            return new CommandResult<AvailabilityResultDTO>
            {
                StatusCode = HttpStatusCode.OK,
                Response = new AvailabilityResultDTO(false, "Room is blocked for maintenance during the selected dates.")
            };
        }

        return new CommandResult<AvailabilityResultDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Response = new AvailabilityResultDTO(true, null)
        };
    }
}
