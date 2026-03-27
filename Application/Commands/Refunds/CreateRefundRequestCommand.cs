using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Refunds;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Refunds;

public record CreateRefundRequestCommand(CreateRefundRequestDTO Refund)
    : IRequest<CommandResult<RefundRequestDTO>>;

public class CreateRefundRequestCommandHandler
    : IRequestHandler<CreateRefundRequestCommand, CommandResult<RefundRequestDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;
    private readonly ILogger<CreateRefundRequestCommandHandler> _logger;

    public CreateRefundRequestCommandHandler(
        AppDbContext context,
        IAuditService audit,
        ILogger<CreateRefundRequestCommandHandler> logger)
    {
        _context = context;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<RefundRequestDTO>> Handle(
        CreateRefundRequestCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Refund;

        var booking = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Payment)
            .FirstOrDefaultAsync(b => b.Id == dto.BookingId, cancellationToken);

        if (booking is null)
        {
            return new CommandResult<RefundRequestDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Booking not found."]
            };
        }

        if (booking.Payment is null || booking.Payment.Status != PaymentStatus.Completed)
        {
            return new CommandResult<RefundRequestDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["Refund can only be requested for bookings with a completed payment."]
            };
        }

        var existingRefund = await _context.RefundRequests
            .AsNoTracking()
            .AnyAsync(
                r => r.BookingId == dto.BookingId &&
                     r.Status != RefundStatus.Rejected,
                cancellationToken);

        if (existingRefund)
        {
            return new CommandResult<RefundRequestDTO>
            {
                StatusCode = HttpStatusCode.Conflict,
                Errors = ["A refund request already exists for this booking."]
            };
        }

        var refund = new RefundRequest
        {
            BookingId = booking.Id,
            PaymentId = booking.Payment.Id,
            Amount = booking.Payment.Amount,
            Currency = booking.Payment.Currency,
            Status = RefundStatus.Pending,
            Reason = dto.Reason
        };

        await _context.RefundRequests.AddAsync(refund, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Refund request #{RefundId} created for Booking #{BookingId}, amount {Amount} {Currency}",
            refund.Id,
            refund.BookingId,
            refund.Amount,
            refund.Currency);

        await _audit.LogAsync(
            AuditActionType.RefundRequested,
            nameof(RefundRequest),
            refund.Id,
            $"BookingId={booking.Id}, Amount={refund.Amount} {refund.Currency}");

        return new CommandResult<RefundRequestDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Message = "Refund request created. Our team will process it shortly.",
            Response = new RefundRequestDTO
            {
                Id = refund.Id,
                BookingId = refund.BookingId,
                PaymentId = refund.PaymentId,
                Amount = refund.Amount,
                Currency = refund.Currency,
                Status = refund.Status.ToString(),
                Reason = refund.Reason,
                CreatedAt = refund.CreatedAt
            }
        };
    }
}
