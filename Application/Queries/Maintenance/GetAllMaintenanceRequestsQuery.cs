using System.Net;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Maintenance;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Maintenance;

public record GetAllMaintenanceRequestsQuery(PaginationParams Pagination, string? Status, string? Priority)
    : IRequest<CommandResult<PagedResult<MaintenanceRequestDTO>>>;

public class GetAllMaintenanceRequestsQueryHandler
    : IRequestHandler<GetAllMaintenanceRequestsQuery, CommandResult<PagedResult<MaintenanceRequestDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllMaintenanceRequestsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<PagedResult<MaintenanceRequestDTO>>> Handle(
        GetAllMaintenanceRequestsQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.MaintenanceRequests
            .AsNoTracking()
            .Include(m => m.Room)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<Domain.Enums.MaintenanceStatus>(request.Status, true, out var statusFilter))
        {
            query = query.Where(m => m.Status == statusFilter);
        }

        if (!string.IsNullOrWhiteSpace(request.Priority) &&
            Enum.TryParse<Domain.Enums.MaintenancePriority>(request.Priority, true, out var priorityFilter))
        {
            query = query.Where(m => m.Priority == priorityFilter);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var requests = await query
            .OrderByDescending(m => m.CreatedAt)
            .Skip((request.Pagination.Page - 1) * request.Pagination.PageSize)
            .Take(request.Pagination.PageSize)
            .ToListAsync(cancellationToken);

        var userIds = requests.Select(m => m.RequestedBy).Distinct().ToList();
        var users = await _context.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => $"{u.FirstName} {u.LastName}".Trim(), cancellationToken);

        var items = requests.Select(m => new MaintenanceRequestDTO
        {
            Id = m.Id,
            RoomId = m.RoomId,
            RoomName = m.Room.Name,
            Title = m.Title,
            Description = m.Description,
            Status = m.Status.ToString(),
            Priority = m.Priority.ToString(),
            IsBlockingRoom = m.IsBlockingRoom,
            BlockStart = m.BlockStart,
            BlockEnd = m.BlockEnd,
            RequestedBy = m.RequestedBy,
            RequestedByName = users.TryGetValue(m.RequestedBy, out var name) ? name : null,
            AssignedTo = m.AssignedTo,
            Notes = m.Notes,
            CreatedAt = m.CreatedAt
        }).ToList();

        var pagedResult = new PagedResult<MaintenanceRequestDTO>
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Pagination.Page,
            PageSize = request.Pagination.PageSize
        };

        return new CommandResult<PagedResult<MaintenanceRequestDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = pagedResult
        };
    }
}
