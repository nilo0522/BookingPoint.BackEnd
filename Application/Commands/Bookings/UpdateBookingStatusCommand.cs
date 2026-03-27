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
                .ThenInclude(r => r.Images.OrderBy(i => i.SortOrder))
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

        booking.Status = newStatus;
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Booking #{BookingId} status updated from {OldStatus} to {NewStatus}",
            booking.Id,
            request.Status.Status,
            newStatus);

        await _audit.LogAsync(
            AuditActionType.BookingStatusUpdated,
            nameof(Booking),
            booking.Id,
            $"OldStatus={request.Status.Status}, NewStatus={newStatus}");

        return new CommandResult<AdminBookingDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = $"Booking status updated to {newStatus}.",
            Response = new AdminBookingDTO
            {
                Id = booking.Id,
                RoomId = booking.RoomId,
                RoomName = booking.Room.Name,
                RoomImageUrl = booking.Room.Images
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
