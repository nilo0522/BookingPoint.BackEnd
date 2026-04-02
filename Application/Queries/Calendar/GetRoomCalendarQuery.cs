using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Calendar;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Calendar;

public record GetRoomCalendarQuery(DateTimeOffset From, DateTimeOffset To)
    : IRequest<CommandResult<List<CalendarRoomDTO>>>;

public class GetRoomCalendarQueryHandler
    : IRequestHandler<GetRoomCalendarQuery, CommandResult<List<CalendarRoomDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetRoomCalendarQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<List<CalendarRoomDTO>>> Handle(
        GetRoomCalendarQuery request,
        CancellationToken cancellationToken)
    {
        var from = request.From;
        var to = request.To;

        // Fetch all rooms with type
        var rooms = await _context.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .OrderBy(r => r.Floor)
            .ThenBy(r => r.Name)
            .ToListAsync(cancellationToken);

        // Fetch bookings that overlap the date range (active = room is reserved/occupied)
        var activeStatuses = new[]
        {
            BookingStatus.Pending,
            BookingStatus.Confirmed,
            BookingStatus.CheckedIn,
        };

        var bookings = await _context.Bookings
            .AsNoTracking()
            .Where(b => b.RoomId != null
                && activeStatuses.Contains(b.Status)
                && b.CheckIn < to
                && b.CheckOut > from)
            .ToListAsync(cancellationToken);

        // Fetch maintenance requests that overlap (blocking only, active statuses)
        var maintenanceStatuses = new[]
        {
            MaintenanceStatus.Pending,
            MaintenanceStatus.InProgress,
        };

        var maintenance = await _context.MaintenanceRequests
            .AsNoTracking()
            .Where(m => m.IsBlockingRoom
                && maintenanceStatuses.Contains(m.Status)
                && m.BlockStart != null
                && m.BlockEnd != null
                && m.BlockStart < to
                && m.BlockEnd > from)
            .ToListAsync(cancellationToken);

        // Build room calendar DTOs
        var result = rooms.Select(room =>
        {
            var events = new List<CalendarEventDTO>();

            // Add booking events
            foreach (var b in bookings.Where(b => b.RoomId == room.Id))
            {
                var guestName = !string.IsNullOrWhiteSpace(b.GuestFirstName)
                    ? $"{b.GuestFirstName} {b.GuestLastName}".Trim()
                    : b.GuestName ?? "Guest";

                events.Add(new CalendarEventDTO
                {
                    Id = b.Id,
                    Type = "booking",
                    Title = guestName,
                    Start = b.CheckIn,
                    End = b.CheckOut,
                    Status = b.Status.ToString(),
                    GuestName = guestName,
                    GuestCount = b.GuestCount,
                });
            }

            // Add maintenance events
            foreach (var m in maintenance.Where(m => m.RoomId == room.Id))
            {
                events.Add(new CalendarEventDTO
                {
                    Id = m.Id,
                    Type = "maintenance",
                    Title = m.Title,
                    Start = m.BlockStart!.Value,
                    End = m.BlockEnd!.Value,
                    Status = m.Status.ToString(),
                    Priority = m.Priority.ToString(),
                });
            }

            return new CalendarRoomDTO
            {
                Id = room.Id,
                Name = room.Name,
                Floor = room.Floor,
                RoomTypeName = room.RoomType.Name,
                Status = room.Status.ToString(),
                Events = events.OrderBy(e => e.Start).ToList(),
            };
        }).ToList();

        return new CommandResult<List<CalendarRoomDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = result
        };
    }
}
