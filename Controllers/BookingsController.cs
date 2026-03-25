using HotelBooking.API.Application;
using HotelBooking.API.Application.Commands.Bookings;
using HotelBooking.API.Application.Queries.Bookings;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Bookings;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Authorize]
[Route("api/bookings")]
public class BookingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BookingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<CommandResult<BookingDTO>>> Create(
        [FromBody] CreateBookingDTO model)
    {
        var result = await _mediator.Send(
            new CreateBookingCommand(model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpGet]
    public async Task<ActionResult<CommandResult<List<BookingDTO>>>> GetMyBookings()
    {
        var result = await _mediator.Send(new GetMyBookingsQuery());

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CommandResult<BookingDetailDTO>>> GetById(int id)
    {
        var result = await _mediator.Send(new GetBookingByIdQuery(id));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
