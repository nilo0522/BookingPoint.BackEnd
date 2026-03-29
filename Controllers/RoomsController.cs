using HotelBooking.API.Application;
using HotelBooking.API.Application.Commands.Rooms;
using HotelBooking.API.Application.Queries.Rooms;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Models.DTO.RoomTypes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RoomsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // ──── Public ────

    [HttpGet]
    public async Task<ActionResult<CommandResult<PagedResult<RoomDTO>>>> GetAll(
        [FromQuery] PaginationParams pagination,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int? minGuests,
        [FromQuery] int? roomTypeId,
        [FromQuery] string? sort,
        [FromQuery] DateTimeOffset? checkIn,
        [FromQuery] DateTimeOffset? checkOut)
    {
        var result = await _mediator.Send(
            new GetAllRoomsQuery(pagination, minPrice, maxPrice, minGuests, roomTypeId, sort, checkIn, checkOut));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CommandResult<RoomDetailDTO>>> GetById(int id)
    {
        var result = await _mediator.Send(new GetRoomByIdQuery(id));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [HttpGet("types")]
    public async Task<ActionResult<CommandResult<List<RoomTypeDTO>>>> GetRoomTypes()
    {
        var result = await _mediator.Send(new GetRoomTypesQuery());

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    // ──── Admin only ────

    [Authorize(Roles = "Admin,HotelManager,FrontDeskOfficer,Housekeeping,Maintenance,ITSupport")]
    [HttpGet("admin")]
    public async Task<ActionResult<CommandResult<PagedResult<AdminRoomDTO>>>> GetAllAdmin(
        [FromQuery] PaginationParams pagination,
        [FromQuery] string? status,
        [FromQuery] string? search)
    {
        var result = await _mediator.Send(new GetAllRoomsAdminQuery(pagination, status, search));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<CommandResult<AdminRoomDTO>>> Create(
        [FromBody] CreateRoomDTO model)
    {
        var result = await _mediator.Send(new CreateRoomCommand(model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    /// <summary>
    /// Create a room and upload images in a single multipart/form-data request.
    /// Accepts file uploads (field: "files") and/or URL-based images
    /// (field: "imageUrls" as a JSON array: [{"url":"...","altText":"...","isPrimary":true}]).
    /// Amenity IDs are passed as a JSON array string (field: "amenityIds": "[1,2,3]").
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPost("with-images")]
    [RequestSizeLimit(50 * 1024 * 1024)] // 50 MB total
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<CommandResult<AdminRoomDTO>>> CreateWithImages(
        [FromForm] CreateRoomWithImagesRequest model)
    {
        var result = await _mediator.Send(new CreateRoomWithImagesCommand(model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CommandResult<AdminRoomDTO>>> Update(
        int id, [FromBody] UpdateRoomDTO model)
    {
        var result = await _mediator.Send(new UpdateRoomCommand(id, model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<CommandResult<bool>>> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteRoomCommand(id));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    /// <summary>
    /// Replace ALL images on an existing room.
    /// Accepts file uploads (field: "files") and/or URL-based images
    /// (field: "imageUrls" as a JSON array: [{"url":"...","altText":"...","isPrimary":true}]).
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}/images")]
    [RequestSizeLimit(50 * 1024 * 1024)] // 50 MB total
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<CommandResult<List<RoomImageDTO>>>> SetImages(
        int id, [FromForm] SetRoomImagesRequest model)
    {
        var result = await _mediator.Send(new SetRoomImagesCommand(id, model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    // ──── Room Types (Admin) ────

    [Authorize(Roles = "Admin")]
    [HttpPost("types")]
    public async Task<ActionResult<CommandResult<RoomTypeDTO>>> CreateRoomType(
        [FromBody] CreateRoomTypeDTO model)
    {
        var result = await _mediator.Send(new CreateRoomTypeCommand(model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("types/{id:int}")]
    public async Task<ActionResult<CommandResult<RoomTypeDTO>>> UpdateRoomType(
        int id, [FromBody] UpdateRoomTypeDTO model)
    {
        var result = await _mediator.Send(new UpdateRoomTypeCommand(id, model));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("types/{id:int}")]
    public async Task<ActionResult<CommandResult<bool>>> DeleteRoomType(int id)
    {
        var result = await _mediator.Send(new DeleteRoomTypeCommand(id));

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
