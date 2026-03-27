using HotelBooking.API.Application;
using HotelBooking.API.Application.Commands.Maintenance;
using HotelBooking.API.Application.Queries.Maintenance;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Maintenance;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Route("api/maintenance")]
[Authorize]
public class MaintenanceController : ControllerBase
{
    private readonly IMediator _mediator;

    public MaintenanceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Maintenance")]
    public async Task<ActionResult<CommandResult<PagedResult<MaintenanceRequestDTO>>>> GetAll(
        [FromQuery] PaginationParams pagination,
        [FromQuery] string? status,
        [FromQuery] string? priority,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetAllMaintenanceRequestsQuery(pagination, status, priority),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Maintenance")]
    public async Task<ActionResult<CommandResult<MaintenanceRequestDTO>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetMaintenanceRequestByIdQuery(id),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CommandResult<MaintenanceRequestDTO>>> Create(
        [FromBody] CreateMaintenanceRequestDTO dto,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CreateMaintenanceRequestCommand(dto),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "Admin,Maintenance")]
    public async Task<ActionResult<CommandResult<MaintenanceRequestDTO>>> UpdateStatus(
        int id,
        [FromBody] UpdateMaintenanceStatusDTO dto,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new UpdateMaintenanceStatusCommand(id, dto),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpPut("{id:int}/cancel")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CommandResult<MaintenanceRequestDTO>>> Cancel(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CancelMaintenanceRequestCommand(id),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
