using HotelBooking.API.Application;
using HotelBooking.API.Application.Commands.Auth;
using HotelBooking.API.Application.Queries.Auth;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HotelBooking.API.Controllers;

[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<CommandResult<LoginUserDTO>>> Login(
        [FromBody] LoginCredentialDTO model)
    {
        var result = await _mediator.Send(
            new LoginUserCommand(model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpPost("register")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<CommandResult<RegisterUserResponseDTO>>> Register(
        [FromBody] RegisterUserDTO model)
    {
        var result = await _mediator.Send(
            new RegisterUserCommand(model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<CommandResult<LoginUserDTO>>> Me()
    {
        var result = await _mediator.Send(new GetCurrentUserQuery());

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
