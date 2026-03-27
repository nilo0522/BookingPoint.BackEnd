using System.Net;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Bookings;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Bookings;

public record GetAllBookingsQuery(PaginationParams Pagination, string? Status)
    : IRequest<CommandResult<PagedResult<AdminBookingDTO>>>;

public class GetAllBookingsQueryHandler
    : IRequestHandler<GetAllBookingsQuery, CommandResult<PagedResult<AdminBookingDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllBookingsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<PagedResult<AdminBookingDTO>>> Handle(
        GetAllBookingsQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
                .ThenInclude(r => r.Images.OrderBy(i => i.SortOrder))
            .Include(b => b.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<Domain.Enums.BookingStatus>(request.Status, true, out var statusFilter))
        {
            query = query.Where(b => b.Status == statusFilter);
        }

        var pagedResult = await query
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
                GuestFirstName = b.GuestFirstName,
                GuestLastName = b.GuestLastName,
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
            .ToPagedResultAsync(request.Pagination, cancellationToken);

        return new CommandResult<PagedResult<AdminBookingDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = pagedResult
        };
    }
}
