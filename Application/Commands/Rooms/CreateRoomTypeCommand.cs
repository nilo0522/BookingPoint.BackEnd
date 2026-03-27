using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Models.DTO.RoomTypes;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;

namespace HotelBooking.API.Application.Commands.Rooms;

public record CreateRoomTypeCommand(CreateRoomTypeDTO RoomType)
    : IRequest<CommandResult<RoomTypeDTO>>;

public class CreateRoomTypeCommandHandler
    : IRequestHandler<CreateRoomTypeCommand, CommandResult<RoomTypeDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;
    private readonly ILogger<CreateRoomTypeCommandHandler> _logger;

    public CreateRoomTypeCommandHandler(
        AppDbContext context,
        IAuditService audit,
        ILogger<CreateRoomTypeCommandHandler> logger)
    {
        _context = context;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<RoomTypeDTO>> Handle(
        CreateRoomTypeCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.RoomType;

        var roomType = new RoomType
        {
            Name = dto.Name,
            Description = dto.Description
        };

        await _context.RoomTypes.AddAsync(roomType, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("RoomType #{Id} created: {Name}", roomType.Id, roomType.Name);

        await _audit.LogAsync(
            AuditActionType.RoomTypeCreated,
            nameof(RoomType),
            roomType.Id);

        return new CommandResult<RoomTypeDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Message = "Room type created successfully.",
            Response = new RoomTypeDTO
            {
                Id = roomType.Id,
                Name = roomType.Name,
                Description = roomType.Description
            }
        };
    }
}
