using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Amenities;
using HotelBooking.API.Models.DTO.Availability;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Availability;

public record GetAllRoomTypesWithAvailabilityQuery(
    DateTimeOffset CheckInDate,
    DateTimeOffset CheckOutDate
) : IRequest<CommandResult<List<RoomTypeWithAvailabilityDTO>>>;

public class GetAllRoomTypesWithAvailabilityQueryHandler
    : IRequestHandler<GetAllRoomTypesWithAvailabilityQuery, CommandResult<List<RoomTypeWithAvailabilityDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllRoomTypesWithAvailabilityQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<List<RoomTypeWithAvailabilityDTO>>> Handle(
        GetAllRoomTypesWithAvailabilityQuery request,
        CancellationToken cancellationToken)
    {
        // Get all room types with their rooms (including images and amenities)
        var roomTypes = await _context.RoomTypes
            .AsNoTracking()
            .Include(rt => rt.Rooms.Where(r => r.Status == RoomStatus.Available))
                .ThenInclude(r => r.Images)
            .Include(rt => rt.Rooms.Where(r => r.Status == RoomStatus.Available))
                .ThenInclude(r => r.RoomAmenities)
                    .ThenInclude(ra => ra.Amenity)
            .OrderBy(rt => rt.Name)
            .ToListAsync(cancellationToken);

        // Get all bookings that overlap with the date range (active ones)
        var overlappingBookings = await _context.Bookings
            .AsNoTracking()
            .Where(b =>
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.CheckedOut &&
                b.CheckIn < request.CheckOutDate &&
                b.CheckOut > request.CheckInDate)
            .Select(b => new { b.RoomId, b.RoomTypeId })
            .ToListAsync(cancellationToken);

        // Get all maintenance requests that overlap
        var maintenanceBlocked = await _context.MaintenanceRequests
            .AsNoTracking()
            .Where(m =>
                m.IsBlockingRoom &&
                m.Status != MaintenanceStatus.Cancelled &&
                m.Status != MaintenanceStatus.Completed &&
                m.BlockStart < request.CheckOutDate &&
                m.BlockEnd > request.CheckInDate)
            .Select(m => m.RoomId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var maintenanceSet = maintenanceBlocked.ToHashSet();

        var result = new List<RoomTypeWithAvailabilityDTO>();

        foreach (var roomType in roomTypes)
        {
            var availableRooms = roomType.Rooms.ToList();
            var allRoomIds = availableRooms.Select(r => r.Id).ToList();

            // Rooms booked (assigned) overlapping
            var bookedRoomIds = overlappingBookings
                .Where(b => b.RoomId != null && allRoomIds.Contains(b.RoomId.Value))
                .Select(b => b.RoomId!.Value)
                .Distinct()
                .ToList();

            // Unassigned bookings for this type overlapping
            var unassignedCount = overlappingBookings
                .Count(b => b.RoomId == null && b.RoomTypeId == roomType.Id);

            // Maintenance-blocked rooms of this type
            var maintenanceCount = allRoomIds.Count(id => maintenanceSet.Contains(id));

            var unavailableCount = bookedRoomIds
                .Union(allRoomIds.Where(id => maintenanceSet.Contains(id)))
                .Distinct()
                .Count();

            var available = Math.Max(allRoomIds.Count - unavailableCount - unassignedCount, 0);

            // Aggregate room type info from a representative room (first available)
            var representativeRoom = availableRooms.FirstOrDefault();

            // Get the primary image or first image from any room of this type
            var primaryImage = availableRooms
                .SelectMany(r => r.Images)
                .OrderByDescending(i => i.IsPrimary)
                .ThenBy(i => i.SortOrder)
                .FirstOrDefault();

            // Collect all unique amenities from rooms of this type
            var amenities = availableRooms
                .SelectMany(r => r.RoomAmenities)
                .Select(ra => ra.Amenity)
                .DistinctBy(a => a.Id)
                .OrderBy(a => a.Name)
                .Select(a => new AmenityDTO { Id = a.Id, Name = a.Name, Icon = a.Icon })
                .ToList();

            // Collect a few images from rooms of this type (distinct, up to 4)
            var images = availableRooms
                .SelectMany(r => r.Images)
                .DistinctBy(i => i.Url)
                .OrderByDescending(i => i.IsPrimary)
                .ThenBy(i => i.SortOrder)
                .Take(4)
                .Select(i => new RoomImageDTO
                {
                    Id = i.Id,
                    Url = i.Url,
                    AltText = i.AltText,
                    SortOrder = i.SortOrder,
                    IsPrimary = i.IsPrimary
                })
                .ToList();

            result.Add(new RoomTypeWithAvailabilityDTO
            {
                RoomTypeId = roomType.Id,
                Name = roomType.Name,
                Description = roomType.Description,
                PricePerNight = representativeRoom?.PricePerNight ?? 0,
                MaxGuests = representativeRoom?.MaxGuests ?? 0,
                BedSize = representativeRoom?.BedSize,
                RoomSize = representativeRoom?.RoomSize,
                ImageUrl = primaryImage?.Url,
                Images = images,
                Amenities = amenities,
                TotalRooms = allRoomIds.Count,
                AvailableRooms = available
            });
        }

        return new CommandResult<List<RoomTypeWithAvailabilityDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = result
        };
    }
}
