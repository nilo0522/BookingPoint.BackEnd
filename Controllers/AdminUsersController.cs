using HotelBooking.API.Application;
using HotelBooking.API.Application.Commands.Account;
using HotelBooking.API.Application.Commands.AdminUsers;
using HotelBooking.API.Application.Queries.AdminUsers;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Account;
using HotelBooking.API.Models.DTO.AdminUsers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Authorize(Roles = "Admin")]
[Route("api/admin/users")]
public class AdminUsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminUsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<CommandResult<PagedResult<StaffUserDTO>>>> GetAll(
        [FromQuery] PaginationParams pagination,
        [FromQuery] string? search,
        [FromQuery] string? role,
        [FromQuery] string? status)
    {
        var result = await _mediator.Send(
            new GetAllStaffUsersQuery(pagination, search, role, status));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CommandResult<StaffUserDetailDTO>>> GetById(
        string id)
    {
        var result = await _mediator.Send(
            new GetStaffUserByIdQuery(id));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpPost]
    public async Task<ActionResult<CommandResult<StaffUserDTO>>> Create(
        [FromBody] CreateStaffUserDTO model)
    {
        var result = await _mediator.Send(
            new CreateStaffUserCommand(model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CommandResult<StaffUserDetailDTO>>> Update(
        string id,
        [FromBody] UpdateStaffUserDTO model)
    {
        var result = await _mediator.Send(
            new UpdateStaffUserCommand(id, model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<CommandResult<StaffUserDetailDTO>>> UpdateStatus(
        string id,
        [FromBody] UpdateStaffStatusDTO model)
    {
        var result = await _mediator.Send(
            new UpdateStaffStatusCommand(id, model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpPut("{id}/reset-password")]
    public async Task<ActionResult<CommandResult<bool>>> ResetPassword(
        string id,
        [FromBody] AdminResetPasswordDTO model)
    {
        var result = await _mediator.Send(
            new AdminResetUserPasswordCommand(id, model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
