using System.Net;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Bookings;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Bookings;

public record GetAllBookingsQuery(
    PaginationParams Pagination,
    string? Status,
    string? Search,
    DateTimeOffset? CheckInFrom,
    DateTimeOffset? CheckInTo,
    int? RoomId)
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
                .ThenInclude(r => r!.Images.OrderBy(i => i.SortOrder))
            .Include(b => b.RoomType)
            .Include(b => b.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<Domain.Enums.BookingStatus>(request.Status, true, out var statusFilter))
        {
            query = query.Where(b => b.Status == statusFilter);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(b =>
                (b.GuestFirstName != null && b.GuestFirstName.ToLower().Contains(search)) ||
                (b.GuestLastName != null && b.GuestLastName.ToLower().Contains(search)) ||
                (b.GuestEmail != null && b.GuestEmail.ToLower().Contains(search)) ||
                (b.GuestName != null && b.GuestName.ToLower().Contains(search)) ||
                (b.User != null && b.User.Email != null && b.User.Email.ToLower().Contains(search)) ||
                b.Id.ToString().Contains(search));
        }

        if (request.CheckInFrom.HasValue)
            query = query.Where(b => b.CheckIn >= request.CheckInFrom.Value);

        if (request.CheckInTo.HasValue)
            query = query.Where(b => b.CheckIn <= request.CheckInTo.Value);

        if (request.RoomId.HasValue)
            query = query.Where(b => b.RoomId == request.RoomId.Value);

        var pagedResult = await query
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new AdminBookingDTO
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
