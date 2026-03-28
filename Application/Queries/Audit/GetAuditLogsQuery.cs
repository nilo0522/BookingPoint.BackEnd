using System.Net;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Audit;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Audit;

public record GetAuditLogsQuery(
    PaginationParams Pagination,
    string? Action,
    string? UserId,
    DateTimeOffset? From,
    DateTimeOffset? To,
    string? EntityType)
    : IRequest<CommandResult<PagedResult<AuditLogDTO>>>;

public class GetAuditLogsQueryHandler
    : IRequestHandler<GetAuditLogsQuery, CommandResult<PagedResult<AuditLogDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAuditLogsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<PagedResult<AuditLogDTO>>> Handle(
        GetAuditLogsQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.AuditLogs
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Action) &&
            Enum.TryParse<Domain.Enums.AuditActionType>(request.Action, true, out var actionFilter))
        {
            query = query.Where(a => a.Action == actionFilter);
        }

        if (!string.IsNullOrWhiteSpace(request.UserId))
            query = query.Where(a => a.UserId == request.UserId);

        if (!string.IsNullOrWhiteSpace(request.EntityType))
            query = query.Where(a => a.EntityType == request.EntityType);

        if (request.From.HasValue)
            query = query.Where(a => a.Timestamp >= request.From.Value);

        if (request.To.HasValue)
            query = query.Where(a => a.Timestamp <= request.To.Value);

        // Join with users to get email for display
        var auditQuery = query
            .OrderByDescending(a => a.Timestamp)
            .GroupJoin(
                _context.Users,
                a => a.UserId,
                u => u.Id,
                (a, users) => new { Audit = a, Users = users })
            .SelectMany(
                x => x.Users.DefaultIfEmpty(),
                (x, user) => new AuditLogDTO
                {
                    Id = x.Audit.Id,
                    UserId = x.Audit.UserId,
                    UserEmail = user != null ? user.Email : null,
                    UserRole = x.Audit.UserRole,
                    Action = x.Audit.Action.ToString(),
                    EntityType = x.Audit.EntityType,
                    EntityId = x.Audit.EntityId,
                    Metadata = x.Audit.Metadata,
                    Timestamp = x.Audit.Timestamp
                });

        var pagedResult = await auditQuery
            .ToPagedResultAsync(request.Pagination, cancellationToken);

        return new CommandResult<PagedResult<AuditLogDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = pagedResult
        };
    }
}
