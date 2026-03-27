using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Maintenance;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Maintenance;

public record CancelMaintenanceRequestCommand(int Id)
    : IRequest<CommandResult<MaintenanceRequestDTO>>;

public class CancelMaintenanceRequestCommandHandler
    : IRequestHandler<CancelMaintenanceRequestCommand, CommandResult<MaintenanceRequestDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public CancelMaintenanceRequestCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<MaintenanceRequestDTO>> Handle(
        CancelMaintenanceRequestCommand request,
        CancellationToken cancellationToken)
    {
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

        if (maintenance.Status == MaintenanceStatus.Completed ||
            maintenance.Status == MaintenanceStatus.Cancelled)
        {
            return new CommandResult<MaintenanceRequestDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = [$"Cannot cancel a {maintenance.Status} maintenance request."]
            };
        }

        maintenance.Status = MaintenanceStatus.Cancelled;
        await _context.SaveChangesAsync(cancellationToken);

        var requestedByUser = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == maintenance.RequestedBy, cancellationToken);

        return new CommandResult<MaintenanceRequestDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Maintenance request cancelled.",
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
}
