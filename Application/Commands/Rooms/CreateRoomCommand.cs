using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Services;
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

    public CreateRoomCommandHandler(AppDbContext context)
    {
        _context = context;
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
            Status = RoomStatus.Available
        };

        await _context.Rooms.AddAsync(room, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // Add image if provided
        if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
        {
            var image = new RoomImage
            {
                RoomId = room.Id,
                Url = dto.ImageUrl,
                AltText = room.Name,
                SortOrder = 0
            };

            await _context.RoomImages.AddAsync(image, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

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
                ImageUrl = dto.ImageUrl,
                CreatedAt = room.CreatedAt
            }
        };
    }
}
