using System.Net;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Refunds;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Refunds;

public record GetAllRefundsQuery(
    PaginationParams Pagination,
    string? Status)
    : IRequest<CommandResult<PagedResult<AdminRefundDTO>>>;

public class GetAllRefundsQueryHandler
    : IRequestHandler<GetAllRefundsQuery, CommandResult<PagedResult<AdminRefundDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllRefundsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<PagedResult<AdminRefundDTO>>> Handle(
        GetAllRefundsQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.RefundRequests
            .AsNoTracking()
            .Include(r => r.Booking)
                .ThenInclude(b => b.Room)
            .Include(r => r.Booking.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<Domain.Enums.RefundStatus>(request.Status, true, out var statusFilter))
        {
            query = query.Where(r => r.Status == statusFilter);
        }

        var pagedResult = await query
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new AdminRefundDTO
            {
                Id = r.Id,
                BookingId = r.BookingId,
                PaymentId = r.PaymentId,
                GuestName = r.Booking.User != null
                    ? (r.Booking.User.FirstName + " " + r.Booking.User.LastName).Trim()
                    : (r.Booking.GuestFirstName != null
                        ? (r.Booking.GuestFirstName + " " + r.Booking.GuestLastName).Trim()
                        : (r.Booking.GuestName ?? "Walk-in Guest")),
                GuestEmail = r.Booking.User != null
                    ? r.Booking.User.Email
                    : r.Booking.GuestEmail,
                RoomName = r.Booking.Room.Name,
                Amount = r.Amount,
                Currency = r.Currency,
                Status = r.Status.ToString(),
                Reason = r.Reason,
                AdminNotes = r.AdminNotes,
                ProcessedBy = r.ProcessedBy,
                ProcessedAt = r.ProcessedAt,
                CreatedAt = r.CreatedAt
            })
            .ToPagedResultAsync(request.Pagination, cancellationToken);

        return new CommandResult<PagedResult<AdminRefundDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = pagedResult
        };
    }
}
