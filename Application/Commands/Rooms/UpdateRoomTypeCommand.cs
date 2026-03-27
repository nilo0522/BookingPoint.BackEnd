using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Models.DTO.RoomTypes;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Rooms;

public record UpdateRoomTypeCommand(int Id, UpdateRoomTypeDTO RoomType)
    : IRequest<CommandResult<RoomTypeDTO>>;

public class UpdateRoomTypeCommandHandler
    : IRequestHandler<UpdateRoomTypeCommand, CommandResult<RoomTypeDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;
    private readonly ILogger<UpdateRoomTypeCommandHandler> _logger;

    public UpdateRoomTypeCommandHandler(
        AppDbContext context,
        IAuditService audit,
        ILogger<UpdateRoomTypeCommandHandler> logger)
    {
        _context = context;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<RoomTypeDTO>> Handle(
        UpdateRoomTypeCommand request,
        CancellationToken cancellationToken)
    {
        var roomType = await _context.RoomTypes
            .FirstOrDefaultAsync(rt => rt.Id == request.Id, cancellationToken);

        if (roomType is null)
        {
            return new CommandResult<RoomTypeDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Room type not found."]
            };
        }

        roomType.Name = request.RoomType.Name;
        roomType.Description = request.RoomType.Description;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("RoomType #{Id} updated: {Name}", roomType.Id, roomType.Name);

        await _audit.LogAsync(
            AuditActionType.RoomTypeUpdated,
            nameof(Domain.Entities.RoomType),
            roomType.Id);

        return new CommandResult<RoomTypeDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Room type updated successfully.",
            Response = new RoomTypeDTO
            {
                Id = roomType.Id,
                Name = roomType.Name,
                Description = roomType.Description
            }
        };
    }
}
