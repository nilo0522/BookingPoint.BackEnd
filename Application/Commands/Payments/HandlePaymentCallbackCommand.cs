using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Payments;
using HotelBooking.API.Services;
using HotelBooking.API.Services.Helpers;
using HotelBooking.API.Services.ICorePayments;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Payments;

public record HandlePaymentCallbackCommand(ICorePaymentCallback Callback, string RawBody)
    : IRequest<CommandResult<bool>>;

public class HandlePaymentCallbackCommandHandler
    : IRequestHandler<HandlePaymentCallbackCommand, CommandResult<bool>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;
    private readonly ILogger<HandlePaymentCallbackCommandHandler> _logger;

    public HandlePaymentCallbackCommandHandler(
        AppDbContext context,
        IConfiguration config,
        ILogger<HandlePaymentCallbackCommandHandler> logger)
    {
        _context = context;
        _config = config;
        _logger = logger;
    }

    public async Task<CommandResult<bool>> Handle(
        HandlePaymentCallbackCommand request,
        CancellationToken cancellationToken)
    {
        var operationId = request.Callback.OperationId ?? "(unknown)";

        // 1. Verify iCore signature
        var secretKey = _config["PAYMENT_ICORE_SECRET_KEY"] ?? string.Empty;
        var callbackSignature = request.Callback.Signature ?? string.Empty;

        if (!PaymentHelper.VerifySha256Signature(request.RawBody, secretKey, callbackSignature))
        {
            _logger.LogWarning(
                "Payment callback signature verification failed for OperationId {OperationId}",
                operationId);

            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.OK,
                Response = false
            };
        }

        // 2. Validate OperationId presence
        if (string.IsNullOrWhiteSpace(request.Callback.OperationId))
        {
            _logger.LogWarning("Payment callback received with empty OperationId");

            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.OK,
                Response = false
            };
        }

        // 3. Find payment by OperationId
        var payment = await _context.Payments
            .Include(p => p.Booking)
            .FirstOrDefaultAsync(p => p.OperationId == request.Callback.OperationId, cancellationToken);

        if (payment is null)
        {
            _logger.LogWarning(
                "Payment callback received for unknown OperationId {OperationId}",
                operationId);

            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.OK,
                Response = false
            };
        }

        // 4. Idempotency — do not re-process a terminal payment status
        if (payment.Status is PaymentStatus.Completed or PaymentStatus.Failed)
        {
            _logger.LogInformation(
                "Payment callback for OperationId {OperationId} ignored — payment already in terminal status {Status}",
                operationId,
                payment.Status);

            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.OK,
                Response = true
            };
        }

        // 5. Map iCore status → PaymentStatus
        var rawStatus = request.Callback.Operation?.Status ?? string.Empty;
        var normalizedStatus = rawStatus.Replace("-", string.Empty);

        payment.ProviderStatus = rawStatus;
        payment.TransactionId = request.Callback.ExternalId;
        payment.PaymentMethod = request.Callback.PaymentMethod ?? payment.PaymentMethod;

        if (Enum.TryParse<ICorePaymentStatus>(normalizedStatus, ignoreCase: true, out var icoreStatus))
        {
            switch (icoreStatus)
            {
                case ICorePaymentStatus.Success:
                    payment.Status = PaymentStatus.Completed;
                    payment.PaidAt = DateTimeOffset.UtcNow;

                    // Auto-confirm booking when payment succeeds — only from Pending
                    if (payment.Booking.Status == BookingStatus.Pending)
                    {
                        payment.Booking.Status = BookingStatus.Confirmed;
                    }

                    _logger.LogInformation(
                        "Payment completed for Booking #{BookingId}, OperationId {OperationId}, Amount {Amount} {Currency}",
                        payment.BookingId,
                        operationId,
                        payment.Amount,
                        payment.Currency);
                    break;

                case ICorePaymentStatus.Fail:
                case ICorePaymentStatus.Expired:
                    payment.Status = PaymentStatus.Failed;

                    _logger.LogInformation(
                        "Payment failed/expired for Booking #{BookingId}, OperationId {OperationId}, ProviderStatus {ProviderStatus}",
                        payment.BookingId,
                        operationId,
                        rawStatus);
                    break;
            }
        }
        else
        {
            _logger.LogWarning(
                "Payment callback received unrecognized status '{RawStatus}' for OperationId {OperationId}",
                rawStatus,
                operationId);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return new CommandResult<bool>
        {
            StatusCode = HttpStatusCode.OK,
            Response = true
        };
    }
}
