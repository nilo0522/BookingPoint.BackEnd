using HotelBooking.API.Application;
using HotelBooking.API.Application.Queries.Guests;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Guests;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Authorize(Roles = "Admin,FrontDesk")]
[Route("api/guests")]
public class GuestsController : ControllerBase
{
    private readonly IMediator _mediator;

    public GuestsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get paginated list of all guests (registered + anonymous), with optional search.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<CommandResult<PagedResult<GuestListDTO>>>> GetAll(
        [FromQuery] PaginationParams pagination,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetAllGuestsQuery(pagination, search),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    /// <summary>
    /// Get detail for a single guest by user ID or email.
    /// </summary>
    [HttpGet("{idOrEmail}")]
    public async Task<ActionResult<CommandResult<GuestDetailDTO>>> GetById(
        string idOrEmail,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetGuestByIdQuery(idOrEmail),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
