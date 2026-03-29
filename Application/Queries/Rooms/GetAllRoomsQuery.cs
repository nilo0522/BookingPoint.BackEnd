using System.Net;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Amenities;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Rooms;

public record GetAllRoomsQuery(
    PaginationParams Pagination,
    decimal? MinPrice,
    decimal? MaxPrice,
    int? MinGuests,
    int? RoomTypeId,
    string? Sort,
    DateTimeOffset? CheckIn,
    DateTimeOffset? CheckOut)
    : IRequest<CommandResult<PagedResult<RoomDTO>>>;

public class GetAllRoomsQueryHandler
    : IRequestHandler<GetAllRoomsQuery, CommandResult<PagedResult<RoomDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllRoomsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<PagedResult<RoomDTO>>> Handle(
        GetAllRoomsQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .Include(r => r.Images.OrderBy(i => i.SortOrder))
            .Include(r => r.RoomAmenities).ThenInclude(ra => ra.Amenity)
            .Where(r => r.Status == RoomStatus.Available)
            .AsQueryable();

        // Price filters
        if (request.MinPrice.HasValue)
            query = query.Where(r => r.PricePerNight >= request.MinPrice.Value);

        if (request.MaxPrice.HasValue)
            query = query.Where(r => r.PricePerNight <= request.MaxPrice.Value);

        // Guest capacity filter
        if (request.MinGuests.HasValue)
            query = query.Where(r => r.MaxGuests >= request.MinGuests.Value);

        // Room type filter
        if (request.RoomTypeId.HasValue)
            query = query.Where(r => r.RoomTypeId == request.RoomTypeId.Value);

        // Availability filter — exclude rooms with overlapping bookings or maintenance blocks
        if (request.CheckIn.HasValue && request.CheckOut.HasValue)
        {
            var checkIn  = request.CheckIn.Value;
            var checkOut = request.CheckOut.Value;

            var bookedRoomIds = _context.Bookings
                .AsNoTracking()
                .Where(b =>
                    (b.Status == BookingStatus.Pending    ||
                     b.Status == BookingStatus.Confirmed  ||
                     b.Status == BookingStatus.CheckedIn) &&
                    b.CheckIn  < checkOut &&
                    b.CheckOut > checkIn)
                .Select(b => b.RoomId);

            var maintenanceBlockedIds = _context.MaintenanceRequests
                .AsNoTracking()
                .Where(m =>
                    m.IsBlockingRoom &&
                    m.Status != MaintenanceStatus.Cancelled &&
                    m.Status != MaintenanceStatus.Completed &&
                    m.BlockStart.HasValue && m.BlockEnd.HasValue &&
                    m.BlockStart.Value < checkOut &&
                    m.BlockEnd.Value   > checkIn)
                .Select(m => m.RoomId);

            query = query.Where(r =>
                !bookedRoomIds.Contains(r.Id) &&
                !maintenanceBlockedIds.Contains(r.Id));
        }

        // Sorting
        query = request.Sort?.ToLowerInvariant() switch
        {
            "price-desc" => query.OrderByDescending(r => r.PricePerNight),
            "name" => query.OrderBy(r => r.Name),
            "guests" => query.OrderByDescending(r => r.MaxGuests),
            _ => query.OrderBy(r => r.PricePerNight), // default: price-asc
        };

        var pagedResult = await query
            .Select(r => new RoomDTO
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                PricePerNight = r.PricePerNight,
                MaxGuests = r.MaxGuests,
                Status = r.Status.ToString(),
                RoomTypeName = r.RoomType.Name,
                BedSize = r.BedSize,
                RoomSize = r.RoomSize,
                ImageUrl = r.Images
                    .OrderBy(i => i.SortOrder)
                    .Select(i => i.Url)
                    .FirstOrDefault(),
                Amenities = r.RoomAmenities
                    .Select(ra => new AmenityDTO
                    {
                        Id = ra.Amenity.Id,
                        Name = ra.Amenity.Name,
                        Icon = ra.Amenity.Icon
                    })
                    .ToList()
            })
            .ToPagedResultAsync(request.Pagination, cancellationToken);

        return new CommandResult<PagedResult<RoomDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = pagedResult
        };
    }
}
