using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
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

        var booking = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
                .ThenInclude(r => r.RoomType)
            .Include(b => b.Room)
                .ThenInclude(r => r.Images.OrderBy(i => i.SortOrder))
            .FirstOrDefaultAsync(
                b => b.Id == request.Id && b.UserId == _currentUser.UserId,
                cancellationToken);

        if (booking is null)
        {
            return new CommandResult<BookingDetailDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Booking not found."]
            };
        }

        var nights = (booking.CheckOut.Date - booking.CheckIn.Date).Days;

        return new CommandResult<BookingDetailDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Response = new BookingDetailDTO
            {
                Id = booking.Id,
                RoomId = booking.RoomId,
                RoomName = booking.Room.Name,
                RoomTypeName = booking.Room.RoomType.Name,
                PricePerNight = booking.Room.PricePerNight,
                RoomImages = booking.Room.Images
                    .OrderBy(i => i.SortOrder)
                    .Select(i => i.Url)
                    .ToList(),
                CheckInDate = booking.CheckIn,
                CheckOutDate = booking.CheckOut,
                Nights = nights,
                GuestCount = booking.GuestCount,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status.ToString(),
                SpecialRequests = booking.SpecialRequests,
                CreatedAt = booking.CreatedAt
            }
        };
    }
}
