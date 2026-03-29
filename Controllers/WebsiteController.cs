using HotelBooking.API.Application;
using HotelBooking.API.Application.Commands.Website;
using HotelBooking.API.Application.Queries.Website;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Website;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Route("api/website")]
public class WebsiteController : ControllerBase
{
    private readonly IMediator _mediator;

    public WebsiteController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /* ──── Public ──── */

    [AllowAnonymous]
    [HttpGet("content")]
    public async Task<ActionResult<CommandResult<WebsiteContentDTO>>> GetContent()
    {
        var result = await _mediator.Send(new GetWebsiteContentQuery());
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    /* ──── Admin: Settings ──── */

    [Authorize(Roles = "Admin")]
    [HttpGet("settings")]
    public async Task<ActionResult<CommandResult<WebsiteSettingsDTO>>> GetSettings()
    {
        var result = await _mediator.Send(new GetWebsiteSettingsQuery());
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("settings")]
    public async Task<ActionResult<CommandResult<WebsiteSettingsDTO>>> UpdateSettings(
        [FromBody] UpdateWebsiteSettingsDTO model)
    {
        var result = await _mediator.Send(new UpdateWebsiteSettingsCommand(model));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    /* ──── Admin: Hero Slides ──── */

    [Authorize(Roles = "Admin")]
    [HttpGet("hero-slides")]
    public async Task<ActionResult<CommandResult<List<HeroSlideDTO>>>> GetHeroSlides()
    {
        var result = await _mediator.Send(new GetAllHeroSlidesQuery());
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("hero-slides")]
    public async Task<ActionResult<CommandResult<HeroSlideDTO>>> CreateHeroSlide(
        [FromBody] CreateHeroSlideDTO model)
    {
        var result = await _mediator.Send(new CreateHeroSlideCommand(model));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("hero-slides/{id:int}")]
    public async Task<ActionResult<CommandResult<HeroSlideDTO>>> UpdateHeroSlide(
        int id, [FromBody] UpdateHeroSlideDTO model)
    {
        var result = await _mediator.Send(new UpdateHeroSlideCommand(id, model));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("hero-slides/{id:int}")]
    public async Task<ActionResult<CommandResult<bool>>> DeleteHeroSlide(int id)
    {
        var result = await _mediator.Send(new DeleteHeroSlideCommand(id));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    /* ──── Admin: Promotions ──── */

    [Authorize(Roles = "Admin")]
    [HttpGet("promotions")]
    public async Task<ActionResult<CommandResult<List<PromotionDTO>>>> GetPromotions()
    {
        var result = await _mediator.Send(new GetAllPromotionsQuery());
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("promotions")]
    public async Task<ActionResult<CommandResult<PromotionDTO>>> CreatePromotion(
        [FromBody] CreatePromotionDTO model)
    {
        var result = await _mediator.Send(new CreatePromotionCommand(model));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("promotions/{id:int}")]
    public async Task<ActionResult<CommandResult<PromotionDTO>>> UpdatePromotion(
        int id, [FromBody] UpdatePromotionDTO model)
    {
        var result = await _mediator.Send(new UpdatePromotionCommand(id, model));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("promotions/{id:int}")]
    public async Task<ActionResult<CommandResult<bool>>> DeletePromotion(int id)
    {
        var result = await _mediator.Send(new DeletePromotionCommand(id));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    /* ──── Admin: Service Items ──── */

    [Authorize(Roles = "Admin")]
    [HttpGet("services")]
    public async Task<ActionResult<CommandResult<List<ServiceItemDTO>>>> GetServices()
    {
        var result = await _mediator.Send(new GetAllServiceItemsQuery());
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("services")]
    public async Task<ActionResult<CommandResult<ServiceItemDTO>>> CreateService(
        [FromBody] CreateServiceItemDTO model)
    {
        var result = await _mediator.Send(new CreateServiceItemCommand(model));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("services/{id:int}")]
    public async Task<ActionResult<CommandResult<ServiceItemDTO>>> UpdateService(
        int id, [FromBody] UpdateServiceItemDTO model)
    {
        var result = await _mediator.Send(new UpdateServiceItemCommand(id, model));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("services/{id:int}")]
    public async Task<ActionResult<CommandResult<bool>>> DeleteService(int id)
    {
        var result = await _mediator.Send(new DeleteServiceItemCommand(id));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    /* ──── Admin: Social Links ──── */

    [Authorize(Roles = "Admin")]
    [HttpGet("social-links")]
    public async Task<ActionResult<CommandResult<List<SocialLinkDTO>>>> GetSocialLinks()
    {
        var result = await _mediator.Send(new GetAllSocialLinksQuery());
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("social-links")]
    public async Task<ActionResult<CommandResult<SocialLinkDTO>>> CreateSocialLink(
        [FromBody] CreateSocialLinkDTO model)
    {
        var result = await _mediator.Send(new CreateSocialLinkCommand(model));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("social-links/{id:int}")]
    public async Task<ActionResult<CommandResult<SocialLinkDTO>>> UpdateSocialLink(
        int id, [FromBody] UpdateSocialLinkDTO model)
    {
        var result = await _mediator.Send(new UpdateSocialLinkCommand(id, model));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("social-links/{id:int}")]
    public async Task<ActionResult<CommandResult<bool>>> DeleteSocialLink(int id)
    {
        var result = await _mediator.Send(new DeleteSocialLinkCommand(id));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    /* ──── Admin: Featured Rooms ──── */

    [Authorize(Roles = "Admin")]
    [HttpGet("featured-rooms")]
    public async Task<ActionResult<CommandResult<List<FeaturedRoomDTO>>>> GetFeaturedRooms()
    {
        var result = await _mediator.Send(new GetAllFeaturedRoomsQuery());
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("featured-rooms")]
    public async Task<ActionResult<CommandResult<FeaturedRoomDTO>>> CreateFeaturedRoom(
        [FromBody] CreateFeaturedRoomDTO model)
    {
        var result = await _mediator.Send(new CreateFeaturedRoomCommand(model));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("featured-rooms/{id:int}")]
    public async Task<ActionResult<CommandResult<bool>>> DeleteFeaturedRoom(int id)
    {
        var result = await _mediator.Send(new DeleteFeaturedRoomCommand(id));
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
