using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Refunds;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Refunds;

public record GetRefundsByBookingQuery(int BookingId)
    : IRequest<CommandResult<List<RefundRequestDTO>>>;

public class GetRefundsByBookingQueryHandler
    : IRequestHandler<GetRefundsByBookingQuery, CommandResult<List<RefundRequestDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetRefundsByBookingQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<List<RefundRequestDTO>>> Handle(
        GetRefundsByBookingQuery request,
        CancellationToken cancellationToken)
    {
        var refunds = await _context.RefundRequests
            .AsNoTracking()
            .Where(r => r.BookingId == request.BookingId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new RefundRequestDTO
            {
                Id = r.Id,
                BookingId = r.BookingId,
                PaymentId = r.PaymentId,
                Amount = r.Amount,
                Currency = r.Currency,
                Status = r.Status.ToString(),
                Reason = r.Reason,
                AdminNotes = r.AdminNotes,
                ProcessedBy = r.ProcessedBy,
                ProcessedAt = r.ProcessedAt,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new CommandResult<List<RefundRequestDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = refunds
        };
    }
}
