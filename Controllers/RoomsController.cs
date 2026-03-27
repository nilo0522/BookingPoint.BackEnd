using HotelBooking.API.Application;
using HotelBooking.API.Application.Commands.Rooms;
using HotelBooking.API.Application.Queries.Rooms;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Models.DTO.RoomTypes;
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
    public async Task<ActionResult<CommandResult<PagedResult<RoomDTO>>>> GetAll(
        [FromQuery] PaginationParams pagination,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int? minGuests,
        [FromQuery] int? roomTypeId,
        [FromQuery] string? sort)
    {
        var result = await _mediator.Send(
            new GetAllRoomsQuery(pagination, minPrice, maxPrice, minGuests, roomTypeId, sort));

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
    public async Task<ActionResult<CommandResult<PagedResult<AdminRoomDTO>>>> GetAllAdmin(
        [FromQuery] PaginationParams pagination,
        [FromQuery] string? status)
    {
        var result = await _mediator.Send(new GetAllRoomsAdminQuery(pagination, status));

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

    // ──── Room Types (Admin) ────

    [Authorize(Roles = "Admin")]
    [HttpPost("types")]
    public async Task<ActionResult<CommandResult<RoomTypeDTO>>> CreateRoomType(
        [FromBody] CreateRoomTypeDTO model)
    {
        var result = await _mediator.Send(new CreateRoomTypeCommand(model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("types/{id:int}")]
    public async Task<ActionResult<CommandResult<RoomTypeDTO>>> UpdateRoomType(
        int id, [FromBody] UpdateRoomTypeDTO model)
    {
        var result = await _mediator.Send(new UpdateRoomTypeCommand(id, model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("types/{id:int}")]
    public async Task<ActionResult<CommandResult<bool>>> DeleteRoomType(int id)
    {
        var result = await _mediator.Send(new DeleteRoomTypeCommand(id));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
