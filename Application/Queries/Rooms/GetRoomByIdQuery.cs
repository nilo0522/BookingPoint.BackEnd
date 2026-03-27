using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Amenities;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Rooms;

public record GetRoomByIdQuery(int Id) : IRequest<CommandResult<RoomDetailDTO>>;

public class GetRoomByIdQueryHandler
    : IRequestHandler<GetRoomByIdQuery, CommandResult<RoomDetailDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetRoomByIdQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<RoomDetailDTO>> Handle(
        GetRoomByIdQuery request,
        CancellationToken cancellationToken)
    {
        var room = await _context.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .Include(r => r.Images.OrderBy(i => i.SortOrder))
            .Include(r => r.RoomAmenities).ThenInclude(ra => ra.Amenity)
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

        if (room is null)
        {
            return new CommandResult<RoomDetailDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Room not found."]
            };
        }

        var dto = new RoomDetailDTO
        {
            Id = room.Id,
            Name = room.Name,
            Description = room.Description,
            PricePerNight = room.PricePerNight,
            MaxGuests = room.MaxGuests,
            Status = room.Status.ToString(),
            BedSize = room.BedSize,
            RoomSize = room.RoomSize,
            Floor = room.Floor,
            Inclusions = room.Inclusions,
            RoomType = new RoomTypeDTO
            {
                Id = room.RoomType.Id,
                Name = room.RoomType.Name,
                Description = room.RoomType.Description
            },
            Images = room.Images
                .OrderBy(i => i.SortOrder)
                .Select(i => new RoomImageDTO
                {
                    Id = i.Id,
                    Url = i.Url,
                    AltText = i.AltText,
                    SortOrder = i.SortOrder,
                    IsPrimary = i.IsPrimary
                })
                .ToList(),
            Amenities = room.RoomAmenities
                .Select(ra => new AmenityDTO
                {
                    Id = ra.Amenity.Id,
                    Name = ra.Amenity.Name,
                    Icon = ra.Amenity.Icon
                })
                .ToList()
        };

        return new CommandResult<RoomDetailDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Response = dto
        };
    }
}
