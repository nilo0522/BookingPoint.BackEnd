using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Amenities;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Rooms;

public record CreateRoomCommand(CreateRoomDTO Room)
    : IRequest<CommandResult<AdminRoomDTO>>;

public class CreateRoomCommandHandler
    : IRequestHandler<CreateRoomCommand, CommandResult<AdminRoomDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;
    private readonly ILogger<CreateRoomCommandHandler> _logger;

    public CreateRoomCommandHandler(
        AppDbContext context,
        IAuditService audit,
        ILogger<CreateRoomCommandHandler> logger)
    {
        _context = context;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<AdminRoomDTO>> Handle(
        CreateRoomCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Room;

        var hotel = await _context.Hotels
            .AsNoTracking()
            .AnyAsync(h => h.Id == dto.HotelId, cancellationToken);

        if (!hotel)
        {
            return new CommandResult<AdminRoomDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["Hotel not found."]
            };
        }

        var roomType = await _context.RoomTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(rt => rt.Id == dto.RoomTypeId, cancellationToken);

        if (roomType is null)
        {
            return new CommandResult<AdminRoomDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["Room type not found."]
            };
        }

        var room = new Room
        {
            HotelId = dto.HotelId,
            RoomTypeId = dto.RoomTypeId,
            Name = dto.Name,
            Description = dto.Description,
            PricePerNight = dto.PricePerNight,
            MaxGuests = dto.MaxGuests,
            BedSize = dto.BedSize,
            RoomSize = dto.RoomSize,
            Floor = dto.Floor,
            Inclusions = dto.Inclusions,
            Status = RoomStatus.Available
        };

        await _context.Rooms.AddAsync(room, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // Add images from Images list or legacy single ImageUrl
        var images = BuildImageList(dto, room);
        if (images.Count > 0)
        {
            await _context.RoomImages.AddRangeAsync(images, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // Add amenities
        var amenityDtos = new List<AmenityDTO>();
        if (dto.AmenityIds is { Count: > 0 })
        {
            var amenities = await _context.Amenities
                .Where(a => dto.AmenityIds.Contains(a.Id))
                .ToListAsync(cancellationToken);

            var roomAmenities = amenities.Select(a => new RoomAmenity
            {
                RoomId = room.Id,
                AmenityId = a.Id
            }).ToList();

            await _context.RoomAmenities.AddRangeAsync(roomAmenities, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            amenityDtos = amenities.Select(a => new AmenityDTO
            {
                Id = a.Id,
                Name = a.Name,
                Icon = a.Icon
            }).ToList();
        }

        _logger.LogInformation("Room #{RoomId} created: {RoomName}", room.Id, room.Name);

        await _audit.LogAsync(
            AuditActionType.RoomCreated,
            nameof(Room),
            room.Id);

        return new CommandResult<AdminRoomDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Message = "Room created successfully.",
            Response = new AdminRoomDTO
            {
                Id = room.Id,
                HotelId = room.HotelId,
                RoomTypeId = room.RoomTypeId,
                Name = room.Name,
                Description = room.Description,
                PricePerNight = room.PricePerNight,
                MaxGuests = room.MaxGuests,
                Status = room.Status.ToString(),
                RoomTypeName = roomType.Name,
                BedSize = room.BedSize,
                RoomSize = room.RoomSize,
                Floor = room.Floor,
                Inclusions = room.Inclusions,
                ImageUrl = images
                    .OrderByDescending(i => i.IsPrimary)
                    .ThenBy(i => i.SortOrder)
                    .Select(i => i.Url)
                    .FirstOrDefault(),
                Images = images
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
                Amenities = amenityDtos,
                CreatedAt = room.CreatedAt
            }
        };
    }

    private static List<RoomImage> BuildImageList(CreateRoomDTO dto, Room room)
    {
        var images = new List<RoomImage>();

        if (dto.Images is { Count: > 0 })
        {
            for (var i = 0; i < dto.Images.Count; i++)
            {
                var img = dto.Images[i];
                images.Add(new RoomImage
                {
                    RoomId = room.Id,
                    Url = img.Url,
                    AltText = img.AltText ?? room.Name,
                    SortOrder = i,
                    IsPrimary = img.IsPrimary
                });
            }

            // Ensure exactly one primary
            if (!images.Any(i => i.IsPrimary) && images.Count > 0)
                images[0].IsPrimary = true;
        }
        else if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
        {
            images.Add(new RoomImage
            {
                RoomId = room.Id,
                Url = dto.ImageUrl,
                AltText = room.Name,
                SortOrder = 0,
                IsPrimary = true
            });
        }

        return images;
    }
}
