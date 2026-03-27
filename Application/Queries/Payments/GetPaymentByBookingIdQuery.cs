using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Payments;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuthServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Payments;

public record GetPaymentByBookingIdQuery(int BookingId)
    : IRequest<CommandResult<PaymentResponseDTO>>;

public class GetPaymentByBookingIdQueryHandler
    : IRequestHandler<GetPaymentByBookingIdQuery, CommandResult<PaymentResponseDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetPaymentByBookingIdQueryHandler(
        AppDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<CommandResult<PaymentResponseDTO>> Handle(
        GetPaymentByBookingIdQuery request,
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

        var isPrivileged = _currentUser.Role is "Admin" or "FrontDesk";

        var paymentQuery = _context.Payments
            .AsNoTracking()
            .Include(p => p.Booking)
            .Where(p => p.BookingId == request.BookingId);

        if (!isPrivileged)
            paymentQuery = paymentQuery.Where(p => p.Booking.UserId == _currentUser.UserId);

        var payment = await paymentQuery.FirstOrDefaultAsync(cancellationToken);

        if (payment is null)
        {
            return new CommandResult<PaymentResponseDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Payment not found."]
            };
        }

        return new CommandResult<PaymentResponseDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Response = new PaymentResponseDTO
            {
                Id = payment.Id,
                BookingId = payment.BookingId,
                Amount = payment.Amount,
                Currency = payment.Currency,
                Status = payment.Status.ToString(),
                PaymentMethod = payment.PaymentMethod ?? string.Empty,
                RedirectUrl = payment.RedirectUrl,
                OperationId = payment.OperationId,
                TransactionId = payment.TransactionId,
                PaidAt = payment.PaidAt,
                CreatedAt = payment.CreatedAt
            }
        };
    }
}
