using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Payments;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Payments;

public record CreateGuestPaymentCommand(int BookingId, string Email, string PaymentMethod)
    : IRequest<CommandResult<PaymentResponseDTO>>;

public class CreateGuestPaymentCommandHandler
    : IRequestHandler<CreateGuestPaymentCommand, CommandResult<PaymentResponseDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IPaymentService _paymentService;
    private readonly ILogger<CreateGuestPaymentCommandHandler> _logger;

    public CreateGuestPaymentCommandHandler(
        AppDbContext context,
        IPaymentService paymentService,
        ILogger<CreateGuestPaymentCommandHandler> logger)
    {
        _context = context;
        _paymentService = paymentService;
        _logger = logger;
    }

    public async Task<CommandResult<PaymentResponseDTO>> Handle(
        CreateGuestPaymentCommand request,
        CancellationToken cancellationToken)
    {
        var booking = await _context.Bookings
            .Include(b => b.Payment)
            .FirstOrDefaultAsync(
                b => b.Id == request.BookingId
                     && b.GuestEmail != null
                     && b.GuestEmail.ToLower() == request.Email.Trim().ToLower(),
                cancellationToken);

        if (booking is null)
        {
            return new CommandResult<PaymentResponseDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Booking not found or email does not match."]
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

        // Idempotency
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

        var guestName = $"{booking.GuestFirstName} {booking.GuestLastName}".Trim();

        var paymentRequest = new PaymentRequest
        {
            Amount = booking.TotalPrice.ToString("F2"),
            ByMethod = request.PaymentMethod,
            Currency = "PHP",
            OperationId = operationId,
            PaymentId = booking.Id.ToString(),
            Customer = new CustomerPayment
            {
                Name = guestName,
                Email = booking.GuestEmail ?? string.Empty,
                Phone_Number = booking.GuestPhone ?? string.Empty,
                Address = booking.GuestAddress ?? string.Empty,
                Account_Number = $"GUEST-{booking.Id}",
                Remark = $"Hotel booking #{booking.Id} (guest)"
            }
        };

        var icoreResponse = await _paymentService.ProcessPaymentAsync(paymentRequest);

        if (icoreResponse.Request?.ErrorCode != 0 && icoreResponse.Operation?.Status is null)
        {
            _logger.LogWarning(
                "Guest payment initiation failed for Booking #{BookingId}. ErrorCode: {ErrorCode}",
                booking.Id,
                icoreResponse.Request?.ErrorCode);

            return new CommandResult<PaymentResponseDTO>
            {
                StatusCode = HttpStatusCode.BadGateway,
                Errors = ["Payment provider returned an error."]
            };
        }

        Payment payment;

        if (booking.Payment is not null)
        {
            payment = booking.Payment;
            payment.Amount = booking.TotalPrice;
            payment.Currency = "PHP";
            payment.Status = PaymentStatus.Pending;
            payment.PaymentMethod = request.PaymentMethod;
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
                PaymentMethod = request.PaymentMethod,
                OperationId = icoreResponse.OperationId ?? operationId,
                ExternalTransactionId = icoreResponse.TransId,
                RedirectUrl = icoreResponse.RedirectUrl,
                ProviderStatus = icoreResponse.Operation?.Status
            };
            await _context.Payments.AddAsync(payment, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Guest payment initiated for Booking #{BookingId}, OperationId {OperationId}",
            booking.Id,
            payment.OperationId);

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
