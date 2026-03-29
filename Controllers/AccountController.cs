using HotelBooking.API.Application;
using HotelBooking.API.Application.Commands.Account;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Account;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Authorize]
[Route("api/account")]
public class AccountController : ControllerBase
{
    private readonly IMediator _mediator;

    public AccountController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPut("change-password")]
    public async Task<ActionResult<CommandResult<bool>>> ChangePassword(
        [FromBody] ChangePasswordDTO model)
    {
        var result = await _mediator.Send(
            new ChangeMyPasswordCommand(model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
