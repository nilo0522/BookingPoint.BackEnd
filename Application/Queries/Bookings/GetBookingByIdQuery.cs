using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Bookings;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuthServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Bookings;

public record GetBookingByIdQuery(int Id) : IRequest<CommandResult<BookingDetailDTO>>;

public class GetBookingByIdQueryHandler
    : IRequestHandler<GetBookingByIdQuery, CommandResult<BookingDetailDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetBookingByIdQueryHandler(
        AppDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<CommandResult<BookingDetailDTO>> Handle(
        GetBookingByIdQuery request,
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

        var isPrivileged = _currentUser.Role is "Admin" or "FrontDesk";

        var query = _context.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
                .ThenInclude(r => r!.Images.OrderBy(i => i.SortOrder))
            .Include(b => b.RoomType)
            .Include(b => b.Payment)
            .Where(b => b.Id == request.Id);

        if (!isPrivileged)
            query = query.Where(b => b.UserId == _currentUser.UserId);

        var booking = await query.FirstOrDefaultAsync(cancellationToken);

        if (booking is null)
        {
            return new CommandResult<BookingDetailDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Booking not found."]
            };
        }

        var nights = (booking.CheckOut.Date - booking.CheckIn.Date).Days;
        var canCancel = booking.Status is BookingStatus.Pending or BookingStatus.Confirmed;

        return new CommandResult<BookingDetailDTO>
        {
            StatusCode = HttpStatusCode.OK,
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
                GuestSalutation = booking.GuestSalutation,
                GuestFirstName = booking.GuestFirstName,
                GuestLastName = booking.GuestLastName,
                GuestEmail = booking.GuestEmail,
                GuestPhone = booking.GuestPhone,
                CheckInDate = booking.CheckIn,
                CheckOutDate = booking.CheckOut,
                Nights = nights,
                GuestCount = booking.GuestCount,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status.ToString(),
                CanCancel = canCancel,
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
