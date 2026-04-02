using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Bookings;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using HotelBooking.API.Services.AuthServices;
using HotelBooking.API.Services.NotificationServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Bookings;

public record CancelMyBookingCommand(int BookingId)
    : IRequest<CommandResult<BookingDetailDTO>>;

public class CancelMyBookingCommandHandler
    : IRequestHandler<CancelMyBookingCommand, CommandResult<BookingDetailDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly INotificationService _notification;
    private readonly IAuditService _audit;
    private readonly ILogger<CancelMyBookingCommandHandler> _logger;

    public CancelMyBookingCommandHandler(
        AppDbContext context,
        ICurrentUserService currentUser,
        INotificationService notification,
        IAuditService audit,
        ILogger<CancelMyBookingCommandHandler> logger)
    {
        _context = context;
        _currentUser = currentUser;
        _notification = notification;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<BookingDetailDTO>> Handle(
        CancelMyBookingCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(_currentUser.UserId))
        {
            return new CommandResult<BookingDetailDTO>
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Errors = ["Not authenticated."]
            };
        }

        var booking = await _context.Bookings
            .Include(b => b.Room)
                .ThenInclude(r => r!.Images.OrderBy(i => i.SortOrder))
            .Include(b => b.RoomType)
            .Include(b => b.Payment)
            .Include(b => b.User)
            .FirstOrDefaultAsync(
                b => b.Id == request.BookingId && b.UserId == _currentUser.UserId,
                cancellationToken);

        if (booking is null)
        {
            return new CommandResult<BookingDetailDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Booking not found."]
            };
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            return new CommandResult<BookingDetailDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["This booking has already been cancelled."]
            };
        }

        if (booking.Status is BookingStatus.CheckedIn or BookingStatus.CheckedOut)
        {
            return new CommandResult<BookingDetailDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["This booking cannot be cancelled at this stage."]
            };
        }

        booking.Status = BookingStatus.Cancelled;

        var hasCompletedPayment = booking.Payment?.Status == PaymentStatus.Completed;
        var refundMessage = hasCompletedPayment
            ? "Your booking has been cancelled. A refund request has been noted and our team will process it shortly."
            : "Your booking has been cancelled successfully.";

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Booking #{BookingId} cancelled by customer {UserId}. Payment status: {PaymentStatus}",
            booking.Id,
            _currentUser.UserId,
            booking.Payment?.Status.ToString() ?? "None");

        var guestName = booking.User?.FirstName ?? booking.GuestName ?? "Guest";
        var guestEmail = booking.User?.Email ?? booking.GuestEmail ?? string.Empty;

        await _notification.SendBookingCancelledAsync(new BookingNotification
        {
            BookingId = booking.Id,
            GuestName = guestName,
            GuestEmail = guestEmail,
            RoomName = booking.RoomType?.Name ?? booking.Room?.Name ?? "Room",
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,
            TotalPrice = booking.TotalPrice
        });

        await _audit.LogAsync(
            AuditActionType.BookingCancelled,
            nameof(Domain.Entities.Booking),
            booking.Id,
            $"PaymentStatus={booking.Payment?.Status.ToString() ?? "None"}");

        var nights = (booking.CheckOut.Date - booking.CheckIn.Date).Days;

        return new CommandResult<BookingDetailDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = refundMessage,
            Response = new BookingDetailDTO
            {
                Id = booking.Id,
                RoomId = booking.RoomId,
                RoomTypeId = booking.RoomTypeId,
                RoomName = booking.Room?.Name,
                RoomTypeName = booking.RoomType?.Name ?? string.Empty,
                PricePerNight = booking.Room?.PricePerNight ?? (booking.TotalPrice / Math.Max(nights, 1)),
                MaxGuests = booking.Room?.MaxGuests ?? booking.GuestCount,
                RoomImages = booking.Room?.Images
                    .OrderBy(i => i.SortOrder)
                    .Select(i => i.Url)
                    .ToList() ?? [],
                CheckInDate = booking.CheckIn,
                CheckOutDate = booking.CheckOut,
                Nights = nights,
                GuestCount = booking.GuestCount,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status.ToString(),
                CanCancel = false,
                SpecialRequests = booking.SpecialRequests,
                CreatedAt = booking.CreatedAt,
                UpdatedAt = booking.UpdatedAt,
                Payment = booking.Payment is null ? null : new BookingPaymentSummaryDTO
                {
                    Id = booking.Payment.Id,
                    Status = booking.Payment.Status.ToString(),
                    Amount = booking.Payment.Amount,
                    Currency = booking.Payment.Currency,
                    PaymentMethod = booking.Payment.PaymentMethod,
                    RedirectUrl = booking.Payment.RedirectUrl,
                    PaidAt = booking.Payment.PaidAt
                }
            }
        };
    }
}
