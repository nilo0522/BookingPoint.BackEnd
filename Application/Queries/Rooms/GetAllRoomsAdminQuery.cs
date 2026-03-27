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

public record GetAllRoomsAdminQuery(PaginationParams Pagination, string? Status)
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

        // We need in-memory mapping for Images list, so materialise first
        var totalCount = await query.CountAsync(cancellationToken);

        var rooms = await query
            .OrderBy(r => r.Name)
            .Skip((request.Pagination.Page - 1) * request.Pagination.PageSize)
            .Take(request.Pagination.PageSize)
            .ToListAsync(cancellationToken);

        var items = rooms.Select(r => new AdminRoomDTO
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
            CreatedAt = r.CreatedAt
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
