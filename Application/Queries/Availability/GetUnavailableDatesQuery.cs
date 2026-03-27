using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Availability;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Availability;

public record GetUnavailableDatesQuery(
    int RoomId,
    DateTimeOffset From,
    DateTimeOffset To
) : IRequest<CommandResult<IEnumerable<UnavailableDateDTO>>>;

public class GetUnavailableDatesQueryHandler
    : IRequestHandler<GetUnavailableDatesQuery, CommandResult<IEnumerable<UnavailableDateDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetUnavailableDatesQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<IEnumerable<UnavailableDateDTO>>> Handle(
        GetUnavailableDatesQuery request,
        CancellationToken cancellationToken)
    {
        var roomExists = await _context.Rooms
            .AnyAsync(r => r.Id == request.RoomId, cancellationToken);

        if (!roomExists)
        {
            return new CommandResult<IEnumerable<UnavailableDateDTO>>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Room not found."]
            };
        }

        var bookingBlocks = await _context.Bookings
            .Where(b =>
                b.RoomId == request.RoomId &&
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.CheckedOut &&
                b.CheckIn < request.To &&
                b.CheckOut > request.From)
            .Select(b => new UnavailableDateDTO(b.CheckIn, b.CheckOut, "Booked"))
            .ToListAsync(cancellationToken);

        var maintenanceBlocks = await _context.MaintenanceRequests
            .Where(m =>
                m.RoomId == request.RoomId &&
                m.IsBlockingRoom &&
                m.Status != MaintenanceStatus.Cancelled &&
                m.Status != MaintenanceStatus.Completed &&
                m.BlockStart < request.To &&
                m.BlockEnd > request.From)
            .Select(m => new UnavailableDateDTO(m.BlockStart!.Value, m.BlockEnd!.Value, "Maintenance"))
            .ToListAsync(cancellationToken);

        var result = bookingBlocks
            .Concat(maintenanceBlocks)
            .OrderBy(d => d.Start);

        return new CommandResult<IEnumerable<UnavailableDateDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = result
        };
    }
}
