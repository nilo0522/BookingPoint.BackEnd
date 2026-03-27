using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Maintenance;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using HotelBooking.API.Services.AuthServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Maintenance;

public record CreateMaintenanceRequestCommand(CreateMaintenanceRequestDTO Request)
    : IRequest<CommandResult<MaintenanceRequestDTO>>;

public class CreateMaintenanceRequestCommandHandler
    : IRequestHandler<CreateMaintenanceRequestCommand, CommandResult<MaintenanceRequestDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditService _audit;

    public CreateMaintenanceRequestCommandHandler(
        AppDbContext context,
        ICurrentUserService currentUser,
        IAuditService audit)
    {
        _context = context;
        _currentUser = currentUser;
        _audit = audit;
    }

    public async Task<CommandResult<MaintenanceRequestDTO>> Handle(
        CreateMaintenanceRequestCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Request;

        var room = await _context.Rooms
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == dto.RoomId, cancellationToken);

        if (room is null)
        {
            return new CommandResult<MaintenanceRequestDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Room not found."]
            };
        }

        var priority = Enum.Parse<MaintenancePriority>(dto.Priority, true);

        var maintenance = new MaintenanceRequest
        {
            RoomId = dto.RoomId,
            Title = dto.Title,
            Description = dto.Description,
            Status = MaintenanceStatus.Pending,
            Priority = priority,
            IsBlockingRoom = dto.IsBlockingRoom,
            BlockStart = dto.IsBlockingRoom ? dto.BlockStart : null,
            BlockEnd = dto.IsBlockingRoom ? dto.BlockEnd : null,
            RequestedBy = _currentUser.UserId!,
            AssignedTo = dto.AssignedTo,
            Notes = dto.Notes
        };

        await _context.MaintenanceRequests.AddAsync(maintenance, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.MaintenanceRequestCreated,
            nameof(MaintenanceRequest),
            maintenance.Id,
            $"RoomId={maintenance.RoomId}, Priority={maintenance.Priority}");

        var requestedByUser = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == maintenance.RequestedBy, cancellationToken);

        return new CommandResult<MaintenanceRequestDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Message = "Maintenance request created successfully.",
            Response = new MaintenanceRequestDTO
            {
                Id = maintenance.Id,
                RoomId = maintenance.RoomId,
                RoomName = room.Name,
                Title = maintenance.Title,
                Description = maintenance.Description,
                Status = maintenance.Status.ToString(),
                Priority = maintenance.Priority.ToString(),
                IsBlockingRoom = maintenance.IsBlockingRoom,
                BlockStart = maintenance.BlockStart,
                BlockEnd = maintenance.BlockEnd,
                RequestedBy = maintenance.RequestedBy,
                RequestedByName = requestedByUser != null
                    ? $"{requestedByUser.FirstName} {requestedByUser.LastName}".Trim()
                    : null,
                AssignedTo = maintenance.AssignedTo,
                Notes = maintenance.Notes,
                CreatedAt = maintenance.CreatedAt
            }
        };
    }
}
