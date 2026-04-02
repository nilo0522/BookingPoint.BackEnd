using HotelBooking.API.Application;
using HotelBooking.API.Application.Queries.Availability;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Availability;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Route("api/availability")]
public class AvailabilityController : ControllerBase
{
    private readonly IMediator _mediator;

    public AvailabilityController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("rooms/{roomId}")]
    public async Task<ActionResult<CommandResult<AvailabilityResultDTO>>> CheckAvailability(
        int roomId,
        [FromQuery] DateTimeOffset checkIn,
        [FromQuery] DateTimeOffset checkOut,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CheckRoomAvailabilityQuery(roomId, checkIn, checkOut),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpGet("rooms/{roomId}/unavailable-dates")]
    public async Task<ActionResult<CommandResult<IEnumerable<UnavailableDateDTO>>>> GetUnavailableDates(
        int roomId,
        [FromQuery] DateTimeOffset from,
        [FromQuery] DateTimeOffset to,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetUnavailableDatesQuery(roomId, from, to),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpGet("room-types")]
    public async Task<ActionResult<CommandResult<List<RoomTypeWithAvailabilityDTO>>>> GetAllRoomTypesWithAvailability(
        [FromQuery] DateTimeOffset checkIn,
        [FromQuery] DateTimeOffset checkOut,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetAllRoomTypesWithAvailabilityQuery(checkIn, checkOut),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpGet("room-types/{roomTypeId:int}")]
    public async Task<ActionResult<CommandResult<RoomTypeAvailabilityDTO>>> CheckRoomTypeAvailability(
        int roomTypeId,
        [FromQuery] DateTimeOffset checkIn,
        [FromQuery] DateTimeOffset checkOut,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CheckRoomTypeAvailabilityQuery(roomTypeId, checkIn, checkOut),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin,FrontDesk")]
    [HttpGet("rooms-for-assignment")]
    public async Task<ActionResult<CommandResult<List<AvailableRoomDTO>>>> GetAvailableRoomsForAssignment(
        [FromQuery] int roomTypeId,
        [FromQuery] DateTimeOffset checkIn,
        [FromQuery] DateTimeOffset checkOut,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetAvailableRoomsForAssignmentQuery(roomTypeId, checkIn, checkOut),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
