using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Maintenance;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Maintenance;

public record GetMaintenanceRequestByIdQuery(int Id)
    : IRequest<CommandResult<MaintenanceRequestDTO>>;

public class GetMaintenanceRequestByIdQueryHandler
    : IRequestHandler<GetMaintenanceRequestByIdQuery, CommandResult<MaintenanceRequestDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetMaintenanceRequestByIdQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<MaintenanceRequestDTO>> Handle(
        GetMaintenanceRequestByIdQuery request,
        CancellationToken cancellationToken)
    {
        var maintenance = await _context.MaintenanceRequests
            .AsNoTracking()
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

        var requestedByUser = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == maintenance.RequestedBy, cancellationToken);

        return new CommandResult<MaintenanceRequestDTO>
        {
            StatusCode = HttpStatusCode.OK,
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
