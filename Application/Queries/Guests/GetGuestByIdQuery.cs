using System.Net;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Guests;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Guests;

/// <summary>
/// Looks up a guest by user ID (registered) or email (anonymous).
/// </summary>
public record GetGuestByIdQuery(string IdOrEmail)
    : IRequest<CommandResult<GuestDetailDTO>>;

public class GetGuestByIdQueryHandler
    : IRequestHandler<GetGuestByIdQuery, CommandResult<GuestDetailDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetGuestByIdQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<GuestDetailDTO>> Handle(
        GetGuestByIdQuery request,
        CancellationToken cancellationToken)
    {
        var key = request.IdOrEmail.Trim();

        // ── Try as registered user first ───────────────────────────────────────
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                u => u.Id == key || u.Email == key,
                cancellationToken);

        if (user != null)
        {
            var userBookings = await _context.Bookings
                .AsNoTracking()
                .Include(b => b.Room)
                .Where(b => b.UserId == user.Id)
                .OrderByDescending(b => b.CreatedAt)
                .Select(b => new GuestBookingSummaryDTO
                {
                    Id = b.Id,
                    RoomName = b.Room.Name,
                    CheckInDate = b.CheckIn,
                    CheckOutDate = b.CheckOut,
                    TotalPrice = b.TotalPrice,
                    Status = b.Status.ToString(),
                    CreatedAt = b.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var dto = new GuestDetailDTO
            {
                UserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                Phone = user.MobileNumber,
                IsRegistered = true,
                IsActive = user.IsActive,
                MemberSince = user.CreatedAt,
                TotalBookings = userBookings.Count,
                TotalSpent = userBookings.Sum(b => b.TotalPrice),
                Bookings = userBookings
            };

            return new CommandResult<GuestDetailDTO>
            {
                StatusCode = HttpStatusCode.OK,
                Response = dto
            };
        }

        // ── Try as anonymous guest by email ───────────────────────────────────
        var guestBookings = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Room)
            .Where(b => b.UserId == null && b.GuestEmail == key)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);

        if (guestBookings.Count == 0)
        {
            return new CommandResult<GuestDetailDTO>
            {
                StatusCode = System.Net.HttpStatusCode.NotFound,
                Message = "Guest not found."
            };
        }

        var latest = guestBookings.First();
        var guestDto = new GuestDetailDTO
        {
            UserId = null,
            FirstName = latest.GuestFirstName ?? string.Empty,
            LastName = latest.GuestLastName ?? string.Empty,
            Email = latest.GuestEmail ?? string.Empty,
            Phone = latest.GuestPhone,
            IsRegistered = false,
            IsActive = true,
            MemberSince = null,
            TotalBookings = guestBookings.Count,
            TotalSpent = guestBookings.Sum(b => b.TotalPrice),
            Bookings = guestBookings.Select(b => new GuestBookingSummaryDTO
            {
                Id = b.Id,
                RoomName = b.Room.Name,
                CheckInDate = b.CheckIn,
                CheckOutDate = b.CheckOut,
                TotalPrice = b.TotalPrice,
                Status = b.Status.ToString(),
                CreatedAt = b.CreatedAt
            }).ToList()
        };

        return new CommandResult<GuestDetailDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Response = guestDto
        };
    }
}
