using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Bookings;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuthServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Bookings;

public record GetBookingInvoiceQuery(int BookingId)
    : IRequest<CommandResult<BookingInvoiceDTO>>;

public class GetBookingInvoiceQueryHandler
    : IRequestHandler<GetBookingInvoiceQuery, CommandResult<BookingInvoiceDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetBookingInvoiceQueryHandler(
        AppDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<CommandResult<BookingInvoiceDTO>> Handle(
        GetBookingInvoiceQuery request,
        CancellationToken cancellationToken)
    {
        var booking = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
            .Include(b => b.RoomType)
            .Include(b => b.User)
            .Include(b => b.Payment)
            .FirstOrDefaultAsync(b => b.Id == request.BookingId, cancellationToken);

        if (booking is null)
        {
            return new CommandResult<BookingInvoiceDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Booking not found."]
            };
        }

        // Customer can only see their own invoice
        var isStaff = _currentUser.Role == "Admin" || _currentUser.Role == "FrontDesk";
        if (!isStaff && booking.UserId != _currentUser.UserId)
        {
            return new CommandResult<BookingInvoiceDTO>
            {
                StatusCode = HttpStatusCode.Forbidden,
                Errors = ["You cannot view this invoice."]
            };
        }

        var settings = await _context.WebsiteSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        var nights = (int)(booking.CheckOut.Date - booking.CheckIn.Date).TotalDays;

        var guestName = booking.User is not null
            ? $"{booking.User.FirstName} {booking.User.LastName}".Trim()
            : $"{booking.GuestFirstName} {booking.GuestLastName}".Trim();

        var guestEmail = booking.User?.Email ?? booking.GuestEmail;
        var guestPhone = booking.User?.MobileNumber ?? booking.GuestPhone;

        return new CommandResult<BookingInvoiceDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Response = new BookingInvoiceDTO
            {
                BookingId = booking.Id,
                GuestName = guestName,
                GuestEmail = guestEmail,
                GuestPhone = guestPhone,
                GuestAddress = booking.GuestAddress,
                RoomName = booking.Room?.Name,
                RoomTypeName = booking.RoomType?.Name ?? string.Empty,
                CheckIn = booking.CheckIn,
                CheckOut = booking.CheckOut,
                Nights = nights,
                GuestCount = booking.GuestCount,
                PricePerNight = booking.Room?.PricePerNight ?? (booking.TotalPrice / Math.Max(nights, 1)),
                TotalPrice = booking.TotalPrice,
                SpecialRequests = booking.SpecialRequests,
                BookingStatus = booking.Status.ToString(),
                PaymentStatus = booking.Payment?.Status.ToString(),
                PaymentMethod = booking.Payment?.PaymentMethod,
                PaidAt = booking.Payment?.PaidAt,
                TransactionId = booking.Payment?.TransactionId,
                HotelName = settings?.HotelName,
                HotelAddress = settings?.Address,
                HotelPhone = settings?.ContactNumber,
                HotelEmail = settings?.Email,
                HotelLogoUrl = settings?.LogoUrl,
                CreatedAt = booking.CreatedAt,
            }
        };
    }
}
