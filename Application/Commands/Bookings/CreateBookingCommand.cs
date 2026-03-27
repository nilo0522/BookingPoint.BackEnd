using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Bookings;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using HotelBooking.API.Services.AuthServices;
using HotelBooking.API.Services.NotificationServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Bookings;

public record CreateBookingCommand(CreateBookingDTO Booking)
    : IRequest<CommandResult<BookingDTO>>;

public class CreateBookingCommandHandler
    : IRequestHandler<CreateBookingCommand, CommandResult<BookingDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly INotificationService _notification;
    private readonly IAuditService _audit;
    private readonly ILogger<CreateBookingCommandHandler> _logger;

    public CreateBookingCommandHandler(
        AppDbContext context,
        ICurrentUserService currentUser,
        INotificationService notification,
        IAuditService audit,
        ILogger<CreateBookingCommandHandler> logger)
    {
        _context = context;
        _currentUser = currentUser;
        _notification = notification;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<BookingDTO>> Handle(
        CreateBookingCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Booking;

        if (string.IsNullOrEmpty(_currentUser.UserId))
        {
            return new CommandResult<BookingDTO>
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Errors = ["Not authenticated."]
            };
        }

        // Verify room exists and is available
        var room = await _context.Rooms
            .AsNoTracking()
            .Include(r => r.Images.OrderBy(i => i.SortOrder))
            .FirstOrDefaultAsync(
                r => r.Id == dto.RoomId && r.Status == RoomStatus.Available,
                cancellationToken);

        if (room is null)
        {
            return new CommandResult<BookingDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Room not found or not available."]
            };
        }

        if (dto.GuestCount > room.MaxGuests)
        {
            return new CommandResult<BookingDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = [$"Guest count exceeds room capacity of {room.MaxGuests}."]
            };
        }

        // Check for overlapping bookings
        var hasOverlap = await _context.Bookings
            .AnyAsync(b =>
                b.RoomId == dto.RoomId &&
                b.Status != BookingStatus.Cancelled &&
                b.CheckIn < dto.CheckOutDate &&
                b.CheckOut > dto.CheckInDate,
                cancellationToken);

        if (hasOverlap)
        {
            return new CommandResult<BookingDTO>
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
            return new CommandResult<BookingDTO>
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
            UserId = _currentUser.UserId,
            CheckIn = dto.CheckInDate,
            CheckOut = dto.CheckOutDate,
            GuestCount = dto.GuestCount,
            TotalPrice = totalPrice,
            Status = BookingStatus.Pending,
            SpecialRequests = dto.SpecialRequests
        };

        await _context.Bookings.AddAsync(booking, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Booking #{BookingId} created by user {UserId} for Room #{RoomId}",
            booking.Id,
            _currentUser.UserId,
            booking.RoomId);

        await _notification.SendBookingCreatedAsync(new BookingNotification
        {
            BookingId = booking.Id,
            GuestName = _currentUser.Email ?? "Guest",
            GuestEmail = _currentUser.Email ?? string.Empty,
            RoomName = room.Name,
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,
            TotalPrice = booking.TotalPrice
        });

        await _audit.LogAsync(
            AuditActionType.BookingCreated,
            nameof(Booking),
            booking.Id,
            $"RoomId={booking.RoomId}");

        return new CommandResult<BookingDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Message = "Booking created successfully.",
            Response = new BookingDTO
            {
                Id = booking.Id,
                RoomId = booking.RoomId,
                RoomName = room.Name,
                RoomImageUrl = room.Images
                    .OrderBy(i => i.SortOrder)
                    .Select(i => i.Url)
                    .FirstOrDefault(),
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
