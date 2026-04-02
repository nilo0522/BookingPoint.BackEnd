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

        // Verify room type exists
        var roomType = await _context.RoomTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(rt => rt.Id == dto.RoomTypeId, cancellationToken);

        if (roomType is null)
        {
            return new CommandResult<BookingDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Room type not found."]
            };
        }

        // Get a representative room of this type to validate capacity and calculate price
        var representativeRoom = await _context.Rooms
            .AsNoTracking()
            .Include(r => r.Images.OrderBy(i => i.SortOrder))
            .Where(r => r.RoomTypeId == dto.RoomTypeId && r.Status == RoomStatus.Available)
            .FirstOrDefaultAsync(cancellationToken);

        if (representativeRoom is null)
        {
            return new CommandResult<BookingDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["No available rooms for this room type."]
            };
        }

        if (dto.GuestCount > representativeRoom.MaxGuests)
        {
            return new CommandResult<BookingDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = [$"Guest count exceeds room capacity of {representativeRoom.MaxGuests}."]
            };
        }

        // Count how many rooms of this type are available for the selected dates
        var allRoomIdsOfType = await _context.Rooms
            .AsNoTracking()
            .Where(r => r.RoomTypeId == dto.RoomTypeId && r.Status == RoomStatus.Available)
            .Select(r => r.Id)
            .ToListAsync(cancellationToken);

        var bookedRoomIds = await _context.Bookings
            .AsNoTracking()
            .Where(b =>
                b.RoomId != null &&
                allRoomIdsOfType.Contains(b.RoomId.Value) &&
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.CheckedOut &&
                b.CheckIn < dto.CheckOutDate &&
                b.CheckOut > dto.CheckInDate)
            .Select(b => b.RoomId!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);

        // Also count bookings without a room assigned (same type, overlapping dates)
        var unassignedOverlapping = await _context.Bookings
            .AsNoTracking()
            .CountAsync(b =>
                b.RoomId == null &&
                b.RoomTypeId == dto.RoomTypeId &&
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.CheckedOut &&
                b.CheckIn < dto.CheckOutDate &&
                b.CheckOut > dto.CheckInDate,
                cancellationToken);

        var maintenanceBlockedIds = await _context.MaintenanceRequests
            .AsNoTracking()
            .Where(m =>
                allRoomIdsOfType.Contains(m.RoomId) &&
                m.IsBlockingRoom &&
                m.Status != MaintenanceStatus.Cancelled &&
                m.Status != MaintenanceStatus.Completed &&
                m.BlockStart < dto.CheckOutDate &&
                m.BlockEnd > dto.CheckInDate)
            .Select(m => m.RoomId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var availableCount = allRoomIdsOfType.Count
            - bookedRoomIds.Count
            - maintenanceBlockedIds.Except(bookedRoomIds).Count()
            - unassignedOverlapping;

        if (availableCount <= 0)
        {
            return new CommandResult<BookingDTO>
            {
                StatusCode = HttpStatusCode.Conflict,
                Errors = ["No rooms available for this room type during the selected dates."]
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
        var totalPrice = nights * representativeRoom.PricePerNight;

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
            RoomId = null,              // Room assigned at check-in by admin/front desk
            RoomTypeId = dto.RoomTypeId,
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
            "Booking #{BookingId} created {Flow} for RoomType #{RoomTypeId}",
            booking.Id,
            isAuthenticated ? $"by user {userId}" : $"by guest {dto.GuestEmail}",
            booking.RoomTypeId);

        var notificationEmail = booking.GuestEmail ?? _currentUser.Email ?? string.Empty;

        await _notification.SendBookingCreatedAsync(new BookingNotification
        {
            BookingId = booking.Id,
            GuestName = guestDisplayName,
            GuestEmail = notificationEmail,
            RoomName = roomType.Name,
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,
            TotalPrice = booking.TotalPrice
        });

        await _audit.LogAsync(
            AuditActionType.BookingCreated,
            nameof(Booking),
            booking.Id,
            $"RoomTypeId={booking.RoomTypeId}");

        return new CommandResult<BookingDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Message = "Booking created successfully.",
            Response = new BookingDTO
            {
                Id = booking.Id,
                RoomId = null,
                RoomTypeId = booking.RoomTypeId,
                RoomName = null,
                RoomTypeName = roomType.Name,
                RoomImageUrl = representativeRoom.Images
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
