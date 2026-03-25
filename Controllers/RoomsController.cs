using HotelBooking.API.Application;
using HotelBooking.API.Application.Queries.Rooms;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Rooms;
using MediatR;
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
}
