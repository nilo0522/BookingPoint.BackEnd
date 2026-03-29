using HotelBooking.API.Application;
using HotelBooking.API.Application.Queries.Audit;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Audit;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Authorize(Roles = "Admin")]
[Route("api/audit-logs")]
public class AuditLogsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuditLogsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get paginated audit log entries with optional filters.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<CommandResult<PagedResult<AuditLogDTO>>>> GetAll(
        [FromQuery] PaginationParams pagination,
        [FromQuery] string? action,
        [FromQuery] string? userId,
        [FromQuery] string? entityType,
        [FromQuery] DateTimeOffset? from,
        [FromQuery] DateTimeOffset? to,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetAuditLogsQuery(pagination, action, userId, from, to, entityType),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
