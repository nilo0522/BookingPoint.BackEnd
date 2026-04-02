using System.Net;
using HotelBooking.API.Common.Pagination;
using HotelBooking.API.Common.Responses;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.CompanyFolios;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.CompanyFolios;

public record GetAllCompanyFoliosQuery(
    PaginationParams Pagination,
    string? Search)
    : IRequest<CommandResult<PagedResult<CompanyFolioDTO>>>;

public class GetAllCompanyFoliosQueryHandler
    : IRequestHandler<GetAllCompanyFoliosQuery, CommandResult<PagedResult<CompanyFolioDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllCompanyFoliosQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<PagedResult<CompanyFolioDTO>>> Handle(
        GetAllCompanyFoliosQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.CompanyFolios
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLower();
            query = query.Where(f =>
                f.FolioNumber.ToLower().Contains(term) ||
                f.GuestName.ToLower().Contains(term) ||
                f.CompanyName.ToLower().Contains(term));
        }

        query = query.OrderByDescending(f => f.CreatedAt);

        var pagedResult = await query
            .Select(f => new CompanyFolioDTO
            {
                Id = f.Id,
                FolioNumber = f.FolioNumber,
                GuestName = f.GuestName,
                NumberOfGuests = f.NumberOfGuests,
                CompanyName = f.CompanyName,
                ContactNumber = f.ContactNumber,
                Subtotal = f.Subtotal,
                Total = f.Total,
                AmountPayable = f.AmountPayable,
                TransactionCount = f.Transactions.Count(),
                CreatedByName = f.CreatedByUser != null
                    ? (f.CreatedByUser.FirstName + " " + f.CreatedByUser.LastName).Trim()
                    : null,
                CreatedAt = f.CreatedAt,
            })
            .ToPagedResultAsync(request.Pagination, cancellationToken);

        return new CommandResult<PagedResult<CompanyFolioDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = pagedResult
        };
    }
}
