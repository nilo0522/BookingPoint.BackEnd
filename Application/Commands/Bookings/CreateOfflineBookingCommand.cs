using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Bookings;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Bookings;

public record CreateOfflineBookingCommand(CreateOfflineBookingDTO Booking)
    : IRequest<CommandResult<AdminBookingDTO>>;

public class CreateOfflineBookingCommandHandler
    : IRequestHandler<CreateOfflineBookingCommand, CommandResult<AdminBookingDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public CreateOfflineBookingCommandHandler(AppDbContext context, IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<AdminBookingDTO>> Handle(
        CreateOfflineBookingCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Booking;

        var room = await _context.Rooms
            .Include(r => r.RoomType)
            .Include(r => r.Images.OrderBy(i => i.SortOrder))
            .FirstOrDefaultAsync(
                r => r.Id == dto.RoomId && r.Status == RoomStatus.Available,
                cancellationToken);

        if (room is null)
        {
            return new CommandResult<AdminBookingDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Room not found or not available."]
            };
        }

        if (dto.GuestCount > room.MaxGuests)
        {
            return new CommandResult<AdminBookingDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = [$"Guest count exceeds room capacity of {room.MaxGuests}."]
            };
        }

        var hasOverlap = await _context.Bookings
            .AnyAsync(b =>
                b.RoomId == dto.RoomId &&
                b.Status != BookingStatus.Cancelled &&
                b.CheckIn < dto.CheckOutDate &&
                b.CheckOut > dto.CheckInDate,
                cancellationToken);

        if (hasOverlap)
        {
            return new CommandResult<AdminBookingDTO>
            {
                StatusCode = HttpStatusCode.Conflict,
                Errors = ["Room is already booked for the selected dates."]
            };
        }

        var hasMaintenanceBlock = await _context.MaintenanceRequests
            .AnyAsync(m =>
                m.RoomId == dto.RoomId &&
                m.IsBlockingRoom &&
                m.Status != Domain.Enums.MaintenanceStatus.Cancelled &&
                m.Status != Domain.Enums.MaintenanceStatus.Completed &&
                m.BlockStart < dto.CheckOutDate &&
                m.BlockEnd > dto.CheckInDate,
                cancellationToken);

        if (hasMaintenanceBlock)
        {
            return new CommandResult<AdminBookingDTO>
            {
                StatusCode = HttpStatusCode.Conflict,
                Errors = ["Room is blocked for maintenance during the selected dates."]
            };
        }

        var nights = (dto.CheckOutDate.Date - dto.CheckInDate.Date).Days;
        var totalPrice = nights * room.PricePerNight;

        var booking = new Booking
        {
            RoomId = dto.RoomId,
            RoomTypeId = dto.RoomTypeId ?? room.RoomTypeId,
            UserId = null,
            CheckIn = dto.CheckInDate,
            CheckOut = dto.CheckOutDate,
            GuestCount = dto.GuestCount,
            TotalPrice = totalPrice,
            Status = BookingStatus.Confirmed,
            SpecialRequests = dto.SpecialRequests,
            GuestName = dto.GuestName,
            GuestEmail = dto.GuestEmail,
            GuestPhone = dto.GuestPhone
        };

        // Mark room as Occupied since walk-in is assigned immediately
        room.Status = RoomStatus.Occupied;

        await _context.Bookings.AddAsync(booking, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.OfflineBookingCreated,
            nameof(Booking),
            booking.Id,
            $"RoomId={booking.RoomId}, GuestName={booking.GuestName}");

        return new CommandResult<AdminBookingDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Message = "Offline booking created successfully.",
            Response = new AdminBookingDTO
            {
                Id = booking.Id,
                RoomId = booking.RoomId,
                RoomTypeId = booking.RoomTypeId,
                RoomName = room.Name,
                RoomTypeName = room.RoomType.Name,
                RoomImageUrl = room.Images
                    .OrderBy(i => i.SortOrder)
                    .Select(i => i.Url)
                    .FirstOrDefault(),
                UserId = null,
                UserEmail = null,
                GuestName = booking.GuestName,
                GuestEmail = booking.GuestEmail,
                GuestPhone = booking.GuestPhone,
                CheckInDate = booking.CheckIn,
                CheckOutDate = booking.CheckOut,
                GuestCount = booking.GuestCount,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status.ToString(),
                SpecialRequests = booking.SpecialRequests,
                CreatedAt = booking.CreatedAt
            }
        };
    }
}
