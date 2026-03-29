using HotelBooking.API.Application;
using HotelBooking.API.Application.Commands.Bookings;
using HotelBooking.API.Application.Queries.Bookings;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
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

    // ──── Customer / Guest ────

    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult<CommandResult<BookingDTO>>> Create(
        [FromBody] CreateBookingDTO model)
    {
        var result = await _mediator.Send(
            new CreateBookingCommand(model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpGet("mine")]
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

    [HttpPut("{id:int}/cancel")]
    public async Task<ActionResult<CommandResult<BookingDetailDTO>>> CancelMyBooking(int id)
    {
        var result = await _mediator.Send(new CancelMyBookingCommand(id));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpGet("{id:int}/invoice")]
    public async Task<ActionResult<CommandResult<BookingInvoiceDTO>>> GetInvoice(int id)
    {
        var result = await _mediator.Send(new GetBookingInvoiceQuery(id));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [AllowAnonymous]
    [HttpGet("invoice")]
    public async Task<ActionResult<CommandResult<BookingInvoiceDTO>>> GetGuestInvoice(
        [FromQuery] int bookingId,
        [FromQuery] string email)
    {
        var result = await _mediator.Send(
            new GetGuestBookingInvoiceQuery(bookingId, email));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    // ──── Admin + Front-Desk ────

    [Authorize(Roles = "Admin,FrontDesk")]
    [HttpGet]
    public async Task<ActionResult<CommandResult<PagedResult<AdminBookingDTO>>>> GetAllBookings(
        [FromQuery] PaginationParams pagination,
        [FromQuery] string? status,
        [FromQuery] string? search,
        [FromQuery] DateTimeOffset? checkInFrom,
        [FromQuery] DateTimeOffset? checkInTo,
        [FromQuery] int? roomId)
    {
        var result = await _mediator.Send(new GetAllBookingsQuery(pagination, status, search, checkInFrom, checkInTo, roomId));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin,FrontDesk")]
    [HttpGet("{id:int}/staff")]
    public async Task<ActionResult<CommandResult<StaffBookingDetailDTO>>> GetStaffDetail(int id)
    {
        var result = await _mediator.Send(new GetStaffBookingDetailQuery(id));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin,FrontDesk")]
    [HttpPut("{id:int}/status")]
    public async Task<ActionResult<CommandResult<AdminBookingDTO>>> UpdateStatus(
        int id, [FromBody] UpdateBookingStatusDTO model)
    {
        var result = await _mediator.Send(
            new UpdateBookingStatusCommand(id, model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin,FrontDesk")]
    [HttpPost("offline")]
    public async Task<ActionResult<CommandResult<AdminBookingDTO>>> CreateOffline(
        [FromBody] CreateOfflineBookingDTO model)
    {
        var result = await _mediator.Send(
            new CreateOfflineBookingCommand(model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
