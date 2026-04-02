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

public record UpdateBookingStatusCommand(int Id, UpdateBookingStatusDTO Status)
    : IRequest<CommandResult<AdminBookingDTO>>;

public class UpdateBookingStatusCommandHandler
    : IRequestHandler<UpdateBookingStatusCommand, CommandResult<AdminBookingDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;
    private readonly ILogger<UpdateBookingStatusCommandHandler> _logger;

    public UpdateBookingStatusCommandHandler(
        AppDbContext context,
        IAuditService audit,
        ILogger<UpdateBookingStatusCommandHandler> logger)
    {
        _context = context;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<AdminBookingDTO>> Handle(
        UpdateBookingStatusCommand request,
        CancellationToken cancellationToken)
    {
        var newStatus = Enum.Parse<BookingStatus>(request.Status.Status, true);

        var booking = await _context.Bookings
            .Include(b => b.Room)
                .ThenInclude(r => r!.Images.OrderBy(i => i.SortOrder))
            .Include(b => b.RoomType)
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);

        if (booking is null)
        {
            return new CommandResult<AdminBookingDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Booking not found."]
            };
        }

        // Validate status transitions
        var validTransitions = GetValidTransitions(booking.Status);
        if (!validTransitions.Contains(newStatus))
        {
            return new CommandResult<AdminBookingDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = [$"Cannot change status from {booking.Status} to {newStatus}."]
            };
        }

        // ── Check-In: Assign room and mark it Occupied ──
        if (newStatus == BookingStatus.CheckedIn)
        {
            if (!request.Status.RoomId.HasValue)
            {
                return new CommandResult<AdminBookingDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Errors = ["Room assignment is required for check-in. Please select a room."]
                };
            }

            var room = await _context.Rooms
                .Include(r => r.Images.OrderBy(i => i.SortOrder))
                .FirstOrDefaultAsync(r => r.Id == request.Status.RoomId.Value, cancellationToken);

            if (room is null)
            {
                return new CommandResult<AdminBookingDTO>
                {
                    StatusCode = HttpStatusCode.NotFound,
                    Errors = ["Selected room not found."]
                };
            }

            if (room.Status != RoomStatus.Available)
            {
                return new CommandResult<AdminBookingDTO>
                {
                    StatusCode = HttpStatusCode.Conflict,
                    Errors = [$"Room \"{room.Name}\" is currently {room.Status} and cannot be assigned."]
                };
            }

            if (room.RoomTypeId != booking.RoomTypeId)
            {
                return new CommandResult<AdminBookingDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Errors = ["Selected room does not match the booked room type."]
                };
            }

            booking.RoomId = room.Id;
            room.Status = RoomStatus.Occupied;
        }

        // ── Check-Out: Release the room ──
        if (newStatus == BookingStatus.CheckedOut && booking.RoomId.HasValue)
        {
            var room = booking.Room
                ?? await _context.Rooms.FindAsync([booking.RoomId.Value], cancellationToken);

            if (room is not null)
            {
                var afterStatus = RoomStatus.Available;
                if (!string.IsNullOrWhiteSpace(request.Status.RoomStatusAfterCheckout)
                    && Enum.TryParse<RoomStatus>(request.Status.RoomStatusAfterCheckout, true, out var parsed))
                {
                    afterStatus = parsed;
                }
                room.Status = afterStatus;
            }
        }

        booking.Status = newStatus;
        await _context.SaveChangesAsync(cancellationToken);

        // Reload room with images for response
        if (booking.RoomId.HasValue && booking.Room is null)
        {
            await _context.Entry(booking).Reference(b => b.Room).LoadAsync(cancellationToken);
            if (booking.Room is not null)
                await _context.Entry(booking.Room).Collection(r => r.Images).LoadAsync(cancellationToken);
        }

        _logger.LogInformation(
            "Booking #{BookingId} status updated to {NewStatus}" +
            (newStatus == BookingStatus.CheckedIn ? " with Room #{RoomId}" : ""),
            booking.Id, newStatus, booking.RoomId);

        await _audit.LogAsync(
            AuditActionType.BookingStatusUpdated,
            nameof(Booking),
            booking.Id,
            $"NewStatus={newStatus}" +
            (newStatus == BookingStatus.CheckedIn ? $", RoomId={booking.RoomId}" : ""));

        return new CommandResult<AdminBookingDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = $"Booking status updated to {newStatus}.",
            Response = new AdminBookingDTO
            {
                Id = booking.Id,
                RoomId = booking.RoomId,
                RoomTypeId = booking.RoomTypeId,
                RoomName = booking.Room?.Name,
                RoomTypeName = booking.RoomType?.Name ?? string.Empty,
                RoomImageUrl = booking.Room?.Images
                    .OrderBy(i => i.SortOrder)
                    .Select(i => i.Url)
                    .FirstOrDefault(),
                UserId = booking.UserId,
                UserEmail = booking.User?.Email,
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

    private static List<BookingStatus> GetValidTransitions(BookingStatus current) => current switch
    {
        BookingStatus.Pending => [BookingStatus.Confirmed, BookingStatus.Cancelled],
        BookingStatus.Confirmed => [BookingStatus.CheckedIn, BookingStatus.Cancelled],
        BookingStatus.CheckedIn => [BookingStatus.CheckedOut],
        _ => []
    };
}
