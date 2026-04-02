using System.Net;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Amenities;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Rooms;

public record GetAllRoomsAdminQuery(PaginationParams Pagination, string? Status, string? Search = null)
    : IRequest<CommandResult<PagedResult<AdminRoomDTO>>>;

public class GetAllRoomsAdminQueryHandler
    : IRequestHandler<GetAllRoomsAdminQuery, CommandResult<PagedResult<AdminRoomDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllRoomsAdminQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<PagedResult<AdminRoomDTO>>> Handle(
        GetAllRoomsAdminQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .Include(r => r.Images.OrderBy(i => i.SortOrder))
            .Include(r => r.RoomAmenities).ThenInclude(ra => ra.Amenity)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<Domain.Enums.RoomStatus>(request.Status, true, out var statusFilter))
        {
            query = query.Where(r => r.Status == statusFilter);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLower();
            query = query.Where(r =>
                r.Name.ToLower().Contains(term) ||
                r.RoomType.Name.ToLower().Contains(term));
        }

        // We need in-memory mapping for Images list, so materialise first
        var totalCount = await query.CountAsync(cancellationToken);

        var rooms = await query
            .OrderBy(r => r.Name)
            .Skip((request.Pagination.Page - 1) * request.Pagination.PageSize)
            .Take(request.Pagination.PageSize)
            .ToListAsync(cancellationToken);

        var roomIds = rooms.Select(r => r.Id).ToList();
        var now = DateTimeOffset.UtcNow;

        // Load active/upcoming bookings for these rooms in one query
        var relevantBookings = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Where(b => b.RoomId != null
                && roomIds.Contains(b.RoomId.Value)
                && b.Status != Domain.Enums.BookingStatus.Cancelled
                && b.CheckOut >= now)
            .OrderBy(b => b.CheckIn)
            .Select(b => new
            {
                b.RoomId,
                b.Id,
                GuestName = b.User != null
                    ? (b.User.FirstName + " " + b.User.LastName).Trim()
                    : (b.GuestFirstName != null
                        ? (b.GuestFirstName + " " + b.GuestLastName).Trim()
                        : (b.GuestName ?? "Walk-in Guest")),
                b.CheckIn,
                b.CheckOut,
                Status = b.Status.ToString()
            })
            .ToListAsync(cancellationToken);

        var bookingsByRoom = relevantBookings
            .Where(b => b.RoomId != null)
            .GroupBy(b => b.RoomId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        var items = rooms.Select(r =>
        {
            bookingsByRoom.TryGetValue(r.Id, out var roomBookings);
            var current = roomBookings?.FirstOrDefault(b =>
                b.CheckIn <= now && b.CheckOut >= now);
            var next = roomBookings?.FirstOrDefault(b =>
                b.CheckIn > now);

            return new AdminRoomDTO
            {
                Id = r.Id,
                HotelId = r.HotelId,
                RoomTypeId = r.RoomTypeId,
                Name = r.Name,
                Description = r.Description,
                PricePerNight = r.PricePerNight,
                MaxGuests = r.MaxGuests,
                Status = r.Status.ToString(),
                RoomTypeName = r.RoomType.Name,
                BedSize = r.BedSize,
                RoomSize = r.RoomSize,
                Floor = r.Floor,
                Inclusions = r.Inclusions,
                ImageUrl = r.Images
                    .OrderByDescending(i => i.IsPrimary)
                    .ThenBy(i => i.SortOrder)
                    .Select(i => i.Url)
                    .FirstOrDefault(),
                Images = r.Images
                    .OrderByDescending(i => i.IsPrimary)
                    .ThenBy(i => i.SortOrder)
                    .Select(i => new RoomImageDTO
                    {
                        Id = i.Id,
                        Url = i.Url,
                        AltText = i.AltText,
                        SortOrder = i.SortOrder,
                        IsPrimary = i.IsPrimary
                    })
                    .ToList(),
                Amenities = r.RoomAmenities
                    .Select(ra => new AmenityDTO
                    {
                        Id = ra.Amenity.Id,
                        Name = ra.Amenity.Name,
                        Icon = ra.Amenity.Icon
                    })
                    .ToList(),
                CreatedAt = r.CreatedAt,
                CurrentBooking = current == null ? null : new RoomBookingSnapshotDTO
                {
                    BookingId = current.Id,
                    GuestName = current.GuestName,
                    CheckInDate = current.CheckIn,
                    CheckOutDate = current.CheckOut,
                    Status = current.Status
                },
                NextBooking = next == null ? null : new RoomBookingSnapshotDTO
                {
                    BookingId = next.Id,
                    GuestName = next.GuestName,
                    CheckInDate = next.CheckIn,
                    CheckOutDate = next.CheckOut,
                    Status = next.Status
                }
            };
        }).ToList();

        var pagedResult = new PagedResult<AdminRoomDTO>
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Pagination.Page,
            PageSize = request.Pagination.PageSize
        };

        return new CommandResult<PagedResult<AdminRoomDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = pagedResult
        };
    }
}