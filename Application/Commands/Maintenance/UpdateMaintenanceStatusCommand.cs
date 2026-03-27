using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Maintenance;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Maintenance;

public record UpdateMaintenanceStatusCommand(int Id, UpdateMaintenanceStatusDTO Dto)
    : IRequest<CommandResult<MaintenanceRequestDTO>>;

public class UpdateMaintenanceStatusCommandHandler
    : IRequestHandler<UpdateMaintenanceStatusCommand, CommandResult<MaintenanceRequestDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public UpdateMaintenanceStatusCommandHandler(AppDbContext context, IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<MaintenanceRequestDTO>> Handle(
        UpdateMaintenanceStatusCommand request,
        CancellationToken cancellationToken)
    {
        var newStatus = Enum.Parse<MaintenanceStatus>(request.Dto.Status, true);

        var maintenance = await _context.MaintenanceRequests
            .Include(m => m.Room)
            .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);

        if (maintenance is null)
        {
            return new CommandResult<MaintenanceRequestDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Maintenance request not found."]
            };
        }

        var validTransitions = GetValidTransitions(maintenance.Status);
        if (!validTransitions.Contains(newStatus))
        {
            return new CommandResult<MaintenanceRequestDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = [$"Cannot change status from {maintenance.Status} to {newStatus}."]
            };
        }

        maintenance.Status = newStatus;
        if (request.Dto.Notes is not null)
            maintenance.Notes = request.Dto.Notes;

        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.MaintenanceStatusUpdated,
            nameof(MaintenanceRequest),
            maintenance.Id,
            $"NewStatus={newStatus}");

        var requestedByUser = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == maintenance.RequestedBy, cancellationToken);

        return new CommandResult<MaintenanceRequestDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = $"Maintenance request status updated to {newStatus}.",
            Response = new MaintenanceRequestDTO
            {
                Id = maintenance.Id,
                RoomId = maintenance.RoomId,
                RoomName = maintenance.Room.Name,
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

    private static List<MaintenanceStatus> GetValidTransitions(MaintenanceStatus current) => current switch
    {
        MaintenanceStatus.Pending => [MaintenanceStatus.InProgress, MaintenanceStatus.Cancelled],
        MaintenanceStatus.InProgress => [MaintenanceStatus.Completed, MaintenanceStatus.Cancelled],
        _ => []
    };
}
