using HotelBooking.API.Application;
using HotelBooking.API.Application.Queries.Calendar;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Calendar;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Authorize(Roles = "Admin,FrontDesk,HotelManager,FrontDeskOfficer")]
[Route("api/calendar")]
public class CalendarController : ControllerBase
{
    private readonly IMediator _mediator;

    public CalendarController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("rooms")]
    public async Task<ActionResult<CommandResult<List<CalendarRoomDTO>>>> GetRoomCalendar(
        [FromQuery] DateTimeOffset from,
        [FromQuery] DateTimeOffset to,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetRoomCalendarQuery(from, to),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
