using System.Net;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Payments;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Payments;

public record GetAllPaymentsQuery(
    PaginationParams Pagination,
    string? Status)
    : IRequest<CommandResult<PagedResult<AdminPaymentDTO>>>;

public class GetAllPaymentsQueryHandler
    : IRequestHandler<GetAllPaymentsQuery, CommandResult<PagedResult<AdminPaymentDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllPaymentsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<PagedResult<AdminPaymentDTO>>> Handle(
        GetAllPaymentsQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.Payments
            .AsNoTracking()
            .Include(p => p.Booking)
                .ThenInclude(b => b.Room)
            .Include(p => p.Booking.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<Domain.Enums.PaymentStatus>(request.Status, true, out var statusFilter))
        {
            query = query.Where(p => p.Status == statusFilter);
        }

        var pagedResult = await query
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new AdminPaymentDTO
            {
                Id = p.Id,
                BookingId = p.BookingId,
                GuestName = p.Booking.User != null
                    ? (p.Booking.User.FirstName + " " + p.Booking.User.LastName).Trim()
                    : (p.Booking.GuestFirstName != null
                        ? (p.Booking.GuestFirstName + " " + p.Booking.GuestLastName).Trim()
                        : (p.Booking.GuestName ?? "Walk-in Guest")),
                GuestEmail = p.Booking.User != null
                    ? p.Booking.User.Email
                    : p.Booking.GuestEmail,
                RoomName = p.Booking.Room.Name,
                CheckInDate = p.Booking.CheckIn,
                CheckOutDate = p.Booking.CheckOut,
                Amount = p.Amount,
                Currency = p.Currency,
                Status = p.Status.ToString(),
                PaymentMethod = p.PaymentMethod,
                TransactionId = p.TransactionId,
                PaidAt = p.PaidAt,
                CreatedAt = p.CreatedAt
            })
            .ToPagedResultAsync(request.Pagination, cancellationToken);

        return new CommandResult<PagedResult<AdminPaymentDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = pagedResult
        };
    }
}
