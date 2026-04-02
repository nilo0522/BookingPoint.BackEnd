using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Bookings;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuthServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Bookings;

public record GetStaffBookingDetailQuery(int Id)
    : IRequest<CommandResult<StaffBookingDetailDTO>>;

public class GetStaffBookingDetailQueryHandler
    : IRequestHandler<GetStaffBookingDetailQuery, CommandResult<StaffBookingDetailDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetStaffBookingDetailQueryHandler(
        AppDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<CommandResult<StaffBookingDetailDTO>> Handle(
        GetStaffBookingDetailQuery request,
        CancellationToken cancellationToken)
    {
        if (_currentUser.Role is not ("Admin" or "FrontDesk"))
        {
            return new CommandResult<StaffBookingDetailDTO>
            {
                StatusCode = HttpStatusCode.Forbidden,
                Errors = ["Access denied."]
            };
        }

        var booking = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
                .ThenInclude(r => r!.Images.OrderBy(i => i.SortOrder))
            .Include(b => b.RoomType)
            .Include(b => b.Payment)
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken);

        if (booking is null)
        {
            return new CommandResult<StaffBookingDetailDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Booking not found."]
            };
        }

        var nights = (booking.CheckOut.Date - booking.CheckIn.Date).Days;

        return new CommandResult<StaffBookingDetailDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Response = new StaffBookingDetailDTO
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
                UserId = booking.UserId,
                UserEmail = booking.User?.Email,
                UserName = booking.User is not null
                    ? $"{booking.User.FirstName} {booking.User.LastName}".Trim()
                    : null,
                GuestName = booking.GuestName,
                GuestFirstName = booking.GuestFirstName,
                GuestLastName = booking.GuestLastName,
                GuestSalutation = booking.GuestSalutation,
                GuestEmail = booking.GuestEmail,
                GuestPhone = booking.GuestPhone,
                GuestGender = booking.GuestGender,
                GuestBirthdate = booking.GuestBirthdate,
                GuestNationality = booking.GuestNationality,
                GuestAddress = booking.GuestAddress,
                EstimatedArrivalTime = booking.EstimatedArrivalTime?.ToString(@"hh\:mm"),
                CheckInDate = booking.CheckIn,
                CheckOutDate = booking.CheckOut,
                Nights = nights,
                GuestCount = booking.GuestCount,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status.ToString(),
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
