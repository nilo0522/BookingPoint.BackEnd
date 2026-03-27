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

public record UpdateRoomCommand(int Id, UpdateRoomDTO Room)
    : IRequest<CommandResult<AdminRoomDTO>>;

public class UpdateRoomCommandHandler
    : IRequestHandler<UpdateRoomCommand, CommandResult<AdminRoomDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;
    private readonly ILogger<UpdateRoomCommandHandler> _logger;

    public UpdateRoomCommandHandler(
        AppDbContext context,
        IAuditService audit,
        ILogger<UpdateRoomCommandHandler> logger)
    {
        _context = context;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<AdminRoomDTO>> Handle(
        UpdateRoomCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Room;

        var room = await _context.Rooms
            .Include(r => r.Images.OrderBy(i => i.SortOrder))
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

        if (room is null)
        {
            return new CommandResult<AdminRoomDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Room not found."]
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

        if (!Enum.TryParse<RoomStatus>(dto.Status, true, out var status))
        {
            return new CommandResult<AdminRoomDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["Invalid room status."]
            };
        }

        room.Name = dto.Name;
        room.Description = dto.Description;
        room.PricePerNight = dto.PricePerNight;
        room.MaxGuests = dto.MaxGuests;
        room.RoomTypeId = dto.RoomTypeId;
        room.Status = status;
        room.BedSize = dto.BedSize;
        room.RoomSize = dto.RoomSize;
        room.Floor = dto.Floor;
        room.Inclusions = dto.Inclusions;

        // Handle images: prefer new Images list, fall back to legacy ImageUrl
        if (dto.Images is { Count: > 0 })
        {
            _context.RoomImages.RemoveRange(room.Images);

            var newImages = new List<RoomImage>();
            for (var i = 0; i < dto.Images.Count; i++)
            {
                var img = dto.Images[i];
                newImages.Add(new RoomImage
                {
                    RoomId = room.Id,
                    Url = img.Url,
                    AltText = img.AltText ?? room.Name,
                    SortOrder = i,
                    IsPrimary = img.IsPrimary
                });
            }

            if (!newImages.Any(i => i.IsPrimary) && newImages.Count > 0)
                newImages[0].IsPrimary = true;

            await _context.RoomImages.AddRangeAsync(newImages, cancellationToken);
        }
        else if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
        {
            var existingImage = room.Images.FirstOrDefault();
            if (existingImage is not null)
            {
                existingImage.Url = dto.ImageUrl;
                existingImage.IsPrimary = true;
            }
            else
            {
                var image = new RoomImage
                {
                    RoomId = room.Id,
                    Url = dto.ImageUrl,
                    AltText = room.Name,
                    SortOrder = 0,
                    IsPrimary = true
                };
                await _context.RoomImages.AddAsync(image, cancellationToken);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        // Handle amenities
        if (dto.AmenityIds is not null)
        {
            var existingAmenities = await _context.RoomAmenities
                .Where(ra => ra.RoomId == room.Id)
                .ToListAsync(cancellationToken);

            _context.RoomAmenities.RemoveRange(existingAmenities);

            if (dto.AmenityIds.Count > 0)
            {
                var newAmenities = dto.AmenityIds.Select(id => new RoomAmenity
                {
                    RoomId = room.Id,
                    AmenityId = id
                }).ToList();

                await _context.RoomAmenities.AddRangeAsync(newAmenities, cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        _logger.LogInformation("Room #{RoomId} updated: {RoomName}", room.Id, room.Name);

        await _audit.LogAsync(
            AuditActionType.RoomUpdated,
            nameof(Room),
            room.Id);

        // Reload images for response
        var updatedImages = await _context.RoomImages
            .AsNoTracking()
            .Where(i => i.RoomId == room.Id)
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.SortOrder)
            .ToListAsync(cancellationToken);

        // Reload amenities for response
        var updatedAmenities = await _context.RoomAmenities
            .AsNoTracking()
            .Include(ra => ra.Amenity)
            .Where(ra => ra.RoomId == room.Id)
            .Select(ra => new AmenityDTO
            {
                Id = ra.Amenity.Id,
                Name = ra.Amenity.Name,
                Icon = ra.Amenity.Icon
            })
            .ToListAsync(cancellationToken);

        return new CommandResult<AdminRoomDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Room updated successfully.",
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
                ImageUrl = updatedImages
                    .Select(i => i.Url)
                    .FirstOrDefault(),
                Images = updatedImages
                    .Select(i => new RoomImageDTO
                    {
                        Id = i.Id,
                        Url = i.Url,
                        AltText = i.AltText,
                        SortOrder = i.SortOrder,
                        IsPrimary = i.IsPrimary
                    })
                    .ToList(),
                Amenities = updatedAmenities,
                CreatedAt = room.CreatedAt
            }
        };
    }
}
