using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Bookings;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuthServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Bookings;

public record GetMyBookingsQuery : IRequest<CommandResult<List<BookingDTO>>>;

public class GetMyBookingsQueryHandler
    : IRequestHandler<GetMyBookingsQuery, CommandResult<List<BookingDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetMyBookingsQueryHandler(
        AppDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<CommandResult<List<BookingDTO>>> Handle(
        GetMyBookingsQuery request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(_currentUser.UserId))
        {
            return new CommandResult<List<BookingDTO>>
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Errors = ["Not authenticated."]
            };
        }

        var bookings = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
                .ThenInclude(r => r!.Images.OrderBy(i => i.SortOrder))
            .Include(b => b.RoomType)
            .Where(b => b.UserId == _currentUser.UserId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new BookingDTO
            {
                Id = b.Id,
                RoomId = b.RoomId,
                RoomTypeId = b.RoomTypeId,
                RoomName = b.Room != null ? b.Room.Name : null,
                RoomTypeName = b.RoomType.Name,
                RoomImageUrl = b.Room != null
                    ? b.Room.Images
                        .OrderBy(i => i.SortOrder)
                        .Select(i => i.Url)
                        .FirstOrDefault()
                    : null,
                CheckInDate = b.CheckIn,
                CheckOutDate = b.CheckOut,
                GuestCount = b.GuestCount,
                TotalPrice = b.TotalPrice,
                Status = b.Status.ToString(),
                SpecialRequests = b.SpecialRequests,
                GuestFirstName = b.GuestFirstName,
                GuestLastName = b.GuestLastName,
                GuestEmail = b.GuestEmail,
                CreatedAt = b.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new CommandResult<List<BookingDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = bookings
        };
    }
}
