using HotelBooking.API.Application;
using HotelBooking.API.Application.Commands.Refunds;
using HotelBooking.API.Application.Queries.Refunds;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Refunds;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Route("api/refunds")]
[Authorize]
public class RefundsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RefundsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Create a refund request for a booking (Admin only).
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CommandResult<RefundRequestDTO>>> Create(
        [FromBody] CreateRefundRequestDTO dto,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CreateRefundRequestCommand(dto),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    /// <summary>
    /// Get all refund requests for a booking (Admin, FrontDesk).
    /// </summary>
    [HttpGet("booking/{bookingId:int}")]
    [Authorize(Roles = "Admin,FrontDesk")]
    public async Task<ActionResult<CommandResult<List<RefundRequestDTO>>>> GetByBooking(
        int bookingId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetRefundsByBookingQuery(bookingId),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    /// <summary>
    /// Get paginated list of all refund requests (Admin only).
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CommandResult<PagedResult<AdminRefundDTO>>>> GetAll(
        [FromQuery] PaginationParams pagination,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetAllRefundsQuery(pagination, status),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
