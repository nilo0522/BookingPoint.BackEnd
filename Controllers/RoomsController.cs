using HotelBooking.API.Application;
using HotelBooking.API.Application.Commands.Rooms;
using HotelBooking.API.Application.Queries.Rooms;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Rooms;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RoomsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // ──── Public ────

    [HttpGet]
    public async Task<ActionResult<CommandResult<List<RoomDTO>>>> GetAll()
    {
        var result = await _mediator.Send(new GetAllRoomsQuery());

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CommandResult<RoomDetailDTO>>> GetById(int id)
    {
        var result = await _mediator.Send(new GetRoomByIdQuery(id));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpGet("types")]
    public async Task<ActionResult<CommandResult<List<RoomTypeDTO>>>> GetRoomTypes()
    {
        var result = await _mediator.Send(new GetRoomTypesQuery());

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    // ──── Admin only ────

    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public async Task<ActionResult<CommandResult<List<AdminRoomDTO>>>> GetAllAdmin()
    {
        var result = await _mediator.Send(new GetAllRoomsAdminQuery());

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<CommandResult<AdminRoomDTO>>> Create(
        [FromBody] CreateRoomDTO model)
    {
        var result = await _mediator.Send(new CreateRoomCommand(model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CommandResult<AdminRoomDTO>>> Update(
        int id, [FromBody] UpdateRoomDTO model)
    {
        var result = await _mediator.Send(new UpdateRoomCommand(id, model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<CommandResult<bool>>> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteRoomCommand(id));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
