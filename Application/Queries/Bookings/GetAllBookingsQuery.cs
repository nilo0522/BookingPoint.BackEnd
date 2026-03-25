using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Bookings;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Bookings;

public record GetAllBookingsQuery : IRequest<CommandResult<List<AdminBookingDTO>>>;

public class GetAllBookingsQueryHandler
    : IRequestHandler<GetAllBookingsQuery, CommandResult<List<AdminBookingDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllBookingsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<List<AdminBookingDTO>>> Handle(
        GetAllBookingsQuery request,
        CancellationToken cancellationToken)
    {
        var bookings = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
                .ThenInclude(r => r.Images.OrderBy(i => i.SortOrder))
            .Include(b => b.User)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new AdminBookingDTO
            {
                Id = b.Id,
                RoomId = b.RoomId,
                RoomName = b.Room.Name,
                RoomImageUrl = b.Room.Images
                    .OrderBy(i => i.SortOrder)
                    .Select(i => i.Url)
                    .FirstOrDefault(),
                UserId = b.UserId,
                UserEmail = b.User != null ? b.User.Email : null,
                GuestName = b.GuestName,
                GuestEmail = b.GuestEmail,
                GuestPhone = b.GuestPhone,
                CheckInDate = b.CheckIn,
                CheckOutDate = b.CheckOut,
                GuestCount = b.GuestCount,
                TotalPrice = b.TotalPrice,
                Status = b.Status.ToString(),
                SpecialRequests = b.SpecialRequests,
                CreatedAt = b.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new CommandResult<List<AdminBookingDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = bookings
        };
    }
}
