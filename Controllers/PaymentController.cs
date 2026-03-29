using System.Text.Json;
using HotelBooking.API.Application;
using HotelBooking.API.Application.Commands.Payments;
using HotelBooking.API.Application.Queries.Payments;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Helpers;
using HotelBooking.API.Models.DTO.Payments;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Route("api/payments")]
public class PaymentController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Initiate payment for a booking. Returns a redirect URL for the payment gateway.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<CommandResult<PaymentResponseDTO>>> CreatePayment(
        [FromBody] CreatePaymentDTO dto,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CreatePaymentCommand(dto), cancellationToken);
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    /// <summary>
    /// Initiate payment for a guest booking (no auth required).
    /// Guest must provide their booking ID and registered email.
    /// </summary>
    [HttpPost("guest")]
    [AllowAnonymous]
    public async Task<ActionResult<CommandResult<PaymentResponseDTO>>> CreateGuestPayment(
        [FromBody] CreateGuestPaymentDTO dto,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CreateGuestPaymentCommand(dto.BookingId, dto.Email, dto.PaymentMethod),
            cancellationToken);
        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    /// <summary>
    /// Webhook endpoint called by iCore after payment completes.
    /// Signature is verified inside the handler before any processing occurs.
    /// </summary>
    [HttpPost("callback")]
    [AllowAnonymous]
    public async Task<IActionResult> Callback(CancellationToken cancellationToken)
    {
        string rawBody;
        using (var reader = new System.IO.StreamReader(Request.Body))
        {
            rawBody = await reader.ReadToEndAsync(cancellationToken);
        }

        ICorePaymentCallback? callback;
        try
        {
            callback = JsonSerializer.Deserialize<ICorePaymentCallback>(rawBody);
        }
        catch
        {
            return Ok();
        }

        if (callback is null)
            return Ok();

        await _mediator.Send(new HandlePaymentCallbackCommand(callback, rawBody), cancellationToken);

        // Always return 200 to acknowledge receipt
        return Ok();
    }

    /// <summary>
    /// Get payment details for a booking.
    /// </summary>
    [HttpGet("booking/{bookingId:int}")]
    [Authorize]
    public async Task<ActionResult<CommandResult<PaymentResponseDTO>>> GetByBooking(
        int bookingId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetPaymentByBookingIdQuery(bookingId),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }

    /// <summary>
    /// Get paginated list of all payments (Admin only).
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CommandResult<PagedResult<AdminPaymentDTO>>>> GetAll(
        [FromQuery] PaginationParams pagination,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetAllPaymentsQuery(pagination, status),
            cancellationToken);

        return ResultHelper.ToObjectResult(result, result.StatusCode);
    }
}
