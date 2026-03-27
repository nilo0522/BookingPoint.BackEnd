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
using Microsoft.AspNetCore.Identity;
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
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly INotificationService _notification;
    private readonly IAuditService _audit;
    private readonly ILogger<CreateBookingCommandHandler> _logger;

    public CreateBookingCommandHandler(
        AppDbContext context,
        ICurrentUserService currentUser,
        UserManager<ApplicationUser> userManager,
        INotificationService notification,
        IAuditService audit,
        ILogger<CreateBookingCommandHandler> logger)
    {
        _context = context;
        _currentUser = currentUser;
        _userManager = userManager;
        _notification = notification;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<BookingDTO>> Handle(
        CreateBookingCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Booking;
        var isAuthenticated = _currentUser.IsAuthenticated
            && !string.IsNullOrEmpty(_currentUser.UserId);

        // Guest booking requires guest fields
        if (!isAuthenticated &&
            string.IsNullOrWhiteSpace(dto.GuestFirstName))
        {
            return new CommandResult<BookingDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["Guest information is required for guest bookings."]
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
                m.Status != MaintenanceStatus.Cancelled &&
                m.Status != MaintenanceStatus.Completed &&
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

        // Optional account creation for guest bookings
        string? userId = isAuthenticated ? _currentUser.UserId : null;

        if (!isAuthenticated && dto.CreateAccount
            && !string.IsNullOrWhiteSpace(dto.Password)
            && !string.IsNullOrWhiteSpace(dto.GuestEmail))
        {
            var existingUser = await _userManager
                .FindByEmailAsync(dto.GuestEmail);

            if (existingUser is not null)
            {
                return new CommandResult<BookingDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Errors = ["An account with this email already exists. Please log in instead."]
                };
            }

            var newUser = new ApplicationUser
            {
                UserName = dto.GuestEmail,
                Email = dto.GuestEmail,
                FirstName = dto.GuestFirstName ?? string.Empty,
                LastName = dto.GuestLastName ?? string.Empty,
                MobileNumber = dto.GuestPhone,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(newUser, dto.Password);

            if (!createResult.Succeeded)
            {
                return new CommandResult<BookingDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Errors = createResult.Errors
                        .Select(e => e.Description)
                        .ToList()
                };
            }

            await _userManager.AddToRoleAsync(newUser, UserRole.Customer.ToString());
            userId = newUser.Id;

            _logger.LogInformation(
                "Account created for guest {Email} during booking",
                dto.GuestEmail);
        }

        var nights = (dto.CheckOutDate.Date - dto.CheckInDate.Date).Days;
        var totalPrice = nights * room.PricePerNight;

        // Parse estimated arrival time
        TimeSpan? estimatedArrival = null;
        if (!string.IsNullOrWhiteSpace(dto.EstimatedArrivalTime)
            && TimeSpan.TryParse(dto.EstimatedArrivalTime, out var parsed))
        {
            estimatedArrival = parsed;
        }

        var guestDisplayName = isAuthenticated
            ? (_currentUser.Email ?? "Guest")
            : $"{dto.GuestFirstName} {dto.GuestLastName}".Trim();

        var booking = new Booking
        {
            RoomId = dto.RoomId,
            UserId = userId,
            CheckIn = dto.CheckInDate,
            CheckOut = dto.CheckOutDate,
            GuestCount = dto.GuestCount,
            TotalPrice = totalPrice,
            Status = BookingStatus.Pending,
            SpecialRequests = dto.SpecialRequests,
            GuestName = guestDisplayName,
            GuestSalutation = dto.GuestSalutation,
            GuestFirstName = dto.GuestFirstName,
            GuestLastName = dto.GuestLastName,
            GuestGender = dto.GuestGender,
            GuestBirthdate = dto.GuestBirthdate,
            GuestNationality = dto.GuestNationality,
            GuestEmail = isAuthenticated
                ? _currentUser.Email
                : dto.GuestEmail,
            GuestPhone = dto.GuestPhone,
            GuestAddress = dto.GuestAddress,
            EstimatedArrivalTime = estimatedArrival
        };

        await _context.Bookings.AddAsync(booking, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Booking #{BookingId} created {Flow} for Room #{RoomId}",
            booking.Id,
            isAuthenticated ? $"by user {userId}" : $"by guest {dto.GuestEmail}",
            booking.RoomId);

        var notificationEmail = booking.GuestEmail ?? _currentUser.Email ?? string.Empty;

        await _notification.SendBookingCreatedAsync(new BookingNotification
        {
            BookingId = booking.Id,
            GuestName = guestDisplayName,
            GuestEmail = notificationEmail,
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
                GuestFirstName = booking.GuestFirstName,
                GuestLastName = booking.GuestLastName,
                GuestEmail = booking.GuestEmail,
                CreatedAt = booking.CreatedAt
            }
        };
    }
}
