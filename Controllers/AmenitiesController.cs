using HotelBooking.API.Application;
using HotelBooking.API.Application.Commands.Amenities;
using HotelBooking.API.Application.Queries.Amenities;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Amenities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Route("api/amenities")]
public class AmenitiesController : ControllerBase
{
    private readonly IMediator _mediator;

    public AmenitiesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<CommandResult<List<AmenityDTO>>>> GetAll()
    {
        var result = await _mediator.Send(new GetAllAmenitiesQuery());

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<CommandResult<AmenityDTO>>> Create(
        [FromBody] CreateAmenityDTO model)
    {
        var result = await _mediator.Send(new CreateAmenityCommand(model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CommandResult<AmenityDTO>>> Update(
        int id, [FromBody] UpdateAmenityDTO model)
    {
        var result = await _mediator.Send(new UpdateAmenityCommand(id, model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<CommandResult<bool>>> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteAmenityCommand(id));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
