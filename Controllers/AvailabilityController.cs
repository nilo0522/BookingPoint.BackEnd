using HotelBooking.API.Application;
using HotelBooking.API.Application.Queries.Availability;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Availability;
using MediatR;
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
}
