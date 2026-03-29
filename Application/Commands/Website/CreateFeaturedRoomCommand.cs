using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Website;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Website;

public record CreateFeaturedRoomCommand(CreateFeaturedRoomDTO FeaturedRoom)
    : IRequest<CommandResult<FeaturedRoomDTO>>;

public class CreateFeaturedRoomCommandHandler
    : IRequestHandler<CreateFeaturedRoomCommand, CommandResult<FeaturedRoomDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public CreateFeaturedRoomCommandHandler(
        AppDbContext context,
        IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<FeaturedRoomDTO>> Handle(
        CreateFeaturedRoomCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.FeaturedRoom;

        // Verify room exists
        var room = await _context.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .Include(r => r.Images)
            .FirstOrDefaultAsync(r => r.Id == dto.RoomId, cancellationToken);

        if (room is null)
        {
            return new CommandResult<FeaturedRoomDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["Room not found."]
            };
        }

        // Check if already featured
        var exists = await _context.FeaturedRooms
            .AnyAsync(f => f.RoomId == dto.RoomId, cancellationToken);

        if (exists)
        {
            return new CommandResult<FeaturedRoomDTO>
            {
                StatusCode = HttpStatusCode.Conflict,
                Errors = ["This room is already featured."]
            };
        }

        var featured = new FeaturedRoom
        {
            RoomId = dto.RoomId,
            SortOrder = dto.SortOrder,
        };

        _context.FeaturedRooms.Add(featured);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.FeaturedRoomCreated,
            nameof(FeaturedRoom),
            featured.Id);

        return new CommandResult<FeaturedRoomDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Response = new FeaturedRoomDTO
            {
                Id = featured.Id,
                RoomId = room.Id,
                RoomName = room.Name,
                RoomTypeName = room.RoomType?.Name,
                BasePrice = room.PricePerNight,
                ImageUrl = room.Images.FirstOrDefault()?.Url,
                SortOrder = featured.SortOrder,
            }
        };
    }
}
