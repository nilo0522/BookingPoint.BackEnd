using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Services;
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

    public UpdateRoomCommandHandler(AppDbContext context)
    {
        _context = context;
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

        // Update primary image if provided
        if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
        {
            var existingImage = room.Images.FirstOrDefault();
            if (existingImage is not null)
            {
                existingImage.Url = dto.ImageUrl;
            }
            else
            {
                var image = new Domain.Entities.RoomImage
                {
                    RoomId = room.Id,
                    Url = dto.ImageUrl,
                    AltText = room.Name,
                    SortOrder = 0
                };
                await _context.RoomImages.AddAsync(image, cancellationToken);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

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
                ImageUrl = dto.ImageUrl ?? room.Images
                    .OrderBy(i => i.SortOrder)
                    .Select(i => i.Url)
                    .FirstOrDefault(),
                CreatedAt = room.CreatedAt
            }
        };
    }
}
