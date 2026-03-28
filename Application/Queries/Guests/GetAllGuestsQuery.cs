using System.Net;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Guests;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Guests;

public record GetAllGuestsQuery(PaginationParams Pagination, string? Search)
    : IRequest<CommandResult<PagedResult<GuestListDTO>>>;

public class GetAllGuestsQueryHandler
    : IRequestHandler<GetAllGuestsQuery, CommandResult<PagedResult<GuestListDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllGuestsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<PagedResult<GuestListDTO>>> Handle(
        GetAllGuestsQuery request,
        CancellationToken cancellationToken)
    {
        // ── Registered users that have at least one booking ────────────────────
        var userIdsWithBookings = _context.Bookings
            .AsNoTracking()
            .Where(b => b.UserId != null)
            .Select(b => b.UserId!)
            .Distinct();

        var registeredGuests = await _context.Users
            .AsNoTracking()
            .Where(u => userIdsWithBookings.Contains(u.Id))
            .Select(u => new
            {
                u.Id,
                u.FirstName,
                u.LastName,
                Email = u.Email ?? string.Empty,
                Phone = u.MobileNumber,
                u.IsActive,
                u.CreatedAt
            })
            .ToListAsync(cancellationToken);

        // Load booking aggregates for registered users
        var registeredBookingStats = await _context.Bookings
            .AsNoTracking()
            .Where(b => b.UserId != null)
            .GroupBy(b => b.UserId!)
            .Select(g => new
            {
                UserId = g.Key,
                TotalBookings = g.Count(),
                LastStayDate = g.OrderByDescending(b => b.CheckOut)
                                .Select(b => (DateTimeOffset?)b.CheckOut)
                                .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        var statsMap = registeredBookingStats.ToDictionary(x => x.UserId);

        var registeredDtos = registeredGuests.Select(u =>
        {
            statsMap.TryGetValue(u.Id, out var stats);
            return new GuestListDTO
            {
                Id = u.Id,
                UserId = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                Phone = u.Phone,
                IsRegistered = true,
                IsActive = u.IsActive,
                TotalBookings = stats?.TotalBookings ?? 0,
                LastStayDate = stats?.LastStayDate,
                MemberSince = u.CreatedAt
            };
        }).ToList();

        // ── Anonymous (guest-checkout) bookings — group by email ───────────────
        var anonymousGroups = await _context.Bookings
            .AsNoTracking()
            .Where(b => b.UserId == null && b.GuestEmail != null)
            .GroupBy(b => b.GuestEmail!)
            .Select(g => new
            {
                Email = g.Key,
                TotalBookings = g.Count(),
                LastStayDate = g.OrderByDescending(b => b.CheckOut)
                                .Select(b => (DateTimeOffset?)b.CheckOut)
                                .FirstOrDefault(),
                // Snapshot from most recent booking
                FirstName = g.OrderByDescending(b => b.CreatedAt)
                              .Select(b => b.GuestFirstName ?? string.Empty)
                              .First(),
                LastName = g.OrderByDescending(b => b.CreatedAt)
                            .Select(b => b.GuestLastName ?? string.Empty)
                            .First(),
                Phone = g.OrderByDescending(b => b.CreatedAt)
                          .Select(b => b.GuestPhone)
                          .First()
            })
            .ToListAsync(cancellationToken);

        var anonymousDtos = anonymousGroups.Select(g => new GuestListDTO
        {
            Id = g.Email,
            UserId = null,
            FirstName = g.FirstName,
            LastName = g.LastName,
            Email = g.Email,
            Phone = g.Phone,
            IsRegistered = false,
            IsActive = true,
            TotalBookings = g.TotalBookings,
            LastStayDate = g.LastStayDate,
            MemberSince = null
        }).ToList();

        // ── Merge + search ─────────────────────────────────────────────────────
        var all = registeredDtos.Concat(anonymousDtos).AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            all = all.Where(g =>
                g.FirstName.ToLower().Contains(search) ||
                g.LastName.ToLower().Contains(search) ||
                g.Email.ToLower().Contains(search) ||
                (g.Phone != null && g.Phone.Contains(search)));
        }

        var sorted = all.OrderByDescending(g => g.LastStayDate).ToList();

        var pagination = request.Pagination;
        var totalCount = sorted.Count;
        var items = sorted
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToList();

        var pagedResult = new PagedResult<GuestListDTO>
        {
            Items = items,
            TotalCount = totalCount,
            Page = pagination.Page,
            PageSize = pagination.PageSize
        };

        return new CommandResult<PagedResult<GuestListDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = pagedResult
        };
    }
}
