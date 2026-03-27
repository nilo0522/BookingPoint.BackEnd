using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Payments;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuthServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Payments;

public record CreatePaymentCommand(CreatePaymentDTO Dto)
    : IRequest<CommandResult<PaymentResponseDTO>>;

public class CreatePaymentCommandHandler
    : IRequestHandler<CreatePaymentCommand, CommandResult<PaymentResponseDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IPaymentService _paymentService;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<CreatePaymentCommandHandler> _logger;

    public CreatePaymentCommandHandler(
        AppDbContext context,
        IPaymentService paymentService,
        ICurrentUserService currentUser,
        ILogger<CreatePaymentCommandHandler> logger)
    {
        _context = context;
        _paymentService = paymentService;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<CommandResult<PaymentResponseDTO>> Handle(
        CreatePaymentCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(_currentUser.UserId))
        {
            return new CommandResult<PaymentResponseDTO>
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Errors = ["Not authenticated."]
            };
        }

        var booking = await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Payment)
            .FirstOrDefaultAsync(
                b => b.Id == request.Dto.BookingId && b.UserId == _currentUser.UserId,
                cancellationToken);

        if (booking is null)
        {
            return new CommandResult<PaymentResponseDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Booking not found."]
            };
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            return new CommandResult<PaymentResponseDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["Cannot pay for a cancelled booking."]
            };
        }

        // Idempotency — check existing payment
        if (booking.Payment is not null)
        {
            if (booking.Payment.Status == PaymentStatus.Completed)
            {
                return new CommandResult<PaymentResponseDTO>
                {
                    StatusCode = HttpStatusCode.Conflict,
                    Errors = ["This booking has already been paid."]
                };
            }

            if (booking.Payment.Status == PaymentStatus.Pending)
            {
                return new CommandResult<PaymentResponseDTO>
                {
                    StatusCode = HttpStatusCode.OK,
                    Message = "Payment already initiated.",
                    Response = MapToDTO(booking.Payment)
                };
            }
        }

        var operationId = $"MXA-{booking.Id}-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";

        var paymentRequest = new PaymentRequest
        {
            Amount = booking.TotalPrice.ToString("F2"),
            ByMethod = request.Dto.PaymentMethod,
            Currency = "PHP",
            OperationId = operationId,
            PaymentId = booking.Id.ToString(),
            Customer = new CustomerPayment
            {
                Name = $"{booking.User!.FirstName} {booking.User.LastName}".Trim(),
                Email = booking.User.Email ?? string.Empty,
                Phone_Number = booking.User.MobileNumber ?? string.Empty,
                Address = string.Empty,
                Account_Number = booking.UserId ?? string.Empty,
                Remark = $"Hotel booking #{booking.Id}"
            }
        };

        var icoreResponse = await _paymentService.ProcessPaymentAsync(paymentRequest);

        // Check for provider-level error before persisting
        if (icoreResponse.Request?.ErrorCode != 0 && icoreResponse.Operation?.Status is null)
        {
            var errMsg = icoreResponse.Request?.ErrorCode != 0
                ? ICorePaymentHelper.GetErrorMessage(icoreResponse.Request?.ErrorCode ?? 0)
                : "Payment provider returned an error.";

            _logger.LogWarning(
                "Payment initiation failed for Booking #{BookingId}. Provider ErrorCode: {ErrorCode}",
                booking.Id,
                icoreResponse.Request?.ErrorCode);

            return new CommandResult<PaymentResponseDTO>
            {
                StatusCode = HttpStatusCode.BadGateway,
                Errors = [errMsg]
            };
        }

        Payment payment;

        if (booking.Payment is not null)
        {
            // Retry after Failed/Refunded — update existing record
            payment = booking.Payment;
            payment.Amount = booking.TotalPrice;
            payment.Currency = "PHP";
            payment.Status = PaymentStatus.Pending;
            payment.PaymentMethod = request.Dto.PaymentMethod;
            payment.OperationId = icoreResponse.OperationId ?? operationId;
            payment.ExternalTransactionId = icoreResponse.TransId;
            payment.RedirectUrl = icoreResponse.RedirectUrl;
            payment.ProviderStatus = icoreResponse.Operation?.Status;
            payment.PaidAt = null;
        }
        else
        {
            payment = new Payment
            {
                BookingId = booking.Id,
                Amount = booking.TotalPrice,
                Currency = "PHP",
                Status = PaymentStatus.Pending,
                PaymentMethod = request.Dto.PaymentMethod,
                OperationId = icoreResponse.OperationId ?? operationId,
                ExternalTransactionId = icoreResponse.TransId,
                RedirectUrl = icoreResponse.RedirectUrl,
                ProviderStatus = icoreResponse.Operation?.Status
            };
            await _context.Payments.AddAsync(payment, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Payment initiated for Booking #{BookingId}, OperationId {OperationId}, Amount {Amount} PHP",
            booking.Id,
            payment.OperationId,
            payment.Amount);

        return new CommandResult<PaymentResponseDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Message = "Payment initiated. Redirect the user to the payment URL.",
            Response = MapToDTO(payment)
        };
    }

    private static PaymentResponseDTO MapToDTO(Payment p) => new()
    {
        Id = p.Id,
        BookingId = p.BookingId,
        Amount = p.Amount,
        Currency = p.Currency,
        Status = p.Status.ToString(),
        PaymentMethod = p.PaymentMethod ?? string.Empty,
        RedirectUrl = p.RedirectUrl,
        OperationId = p.OperationId,
        TransactionId = p.TransactionId,
        PaidAt = p.PaidAt,
        CreatedAt = p.CreatedAt
    };
}

file static class ICorePaymentHelper
{
    public static string GetErrorMessage(int errorCode)
    {
        if (Enum.IsDefined(typeof(Services.ICorePayments.ICoreErrorCode), errorCode))
        {
            var code = (Services.ICorePayments.ICoreErrorCode)errorCode;
            return Services.ICorePayments.ICoreErrorMessages.GetMessage(code);
        }
        return "Payment provider returned an unknown error.";
    }
}
