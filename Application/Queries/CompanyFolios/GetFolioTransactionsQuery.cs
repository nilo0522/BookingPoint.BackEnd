using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.CompanyFolios;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.CompanyFolios;

public record GetFolioTransactionsQuery(int FolioId)
    : IRequest<CommandResult<List<CompanyFolioTransactionDTO>>>;

public class GetFolioTransactionsQueryHandler
    : IRequestHandler<GetFolioTransactionsQuery, CommandResult<List<CompanyFolioTransactionDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetFolioTransactionsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<List<CompanyFolioTransactionDTO>>> Handle(
        GetFolioTransactionsQuery request,
        CancellationToken cancellationToken)
    {
        var folioExists = await _context.CompanyFolios
            .AnyAsync(f => f.Id == request.FolioId, cancellationToken);

        if (!folioExists)
        {
            return new CommandResult<List<CompanyFolioTransactionDTO>>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Folio not found."]
            };
        }

        var transactions = await _context.CompanyFolioTransactions
            .AsNoTracking()
            .Include(t => t.Items.OrderBy(i => i.SortOrder))
            .Where(t => t.CompanyFolioId == request.FolioId)
            .OrderBy(t => t.TransactionNumber)
            .Select(t => new CompanyFolioTransactionDTO
            {
                Id = t.Id,
                CompanyFolioId = t.CompanyFolioId,
                TransactionNumber = t.TransactionNumber,
                CheckInDate = t.CheckInDate,
                CheckOutDate = t.CheckOutDate,
                NumberOfGuests = t.NumberOfGuests,
                RoomName = t.RoomName,
                BillingArrangement = t.BillingArrangement,
                Remarks = t.Remarks,
                LessDeposit = t.LessDeposit,
                IncidentalFee = t.IncidentalFee,
                Subtotal = t.Subtotal,
                ServiceCharge = t.ServiceCharge,
                VatAmount = t.VatAmount,
                Total = t.Total,
                AmountPayable = t.AmountPayable,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt,
                Items = t.Items
                    .OrderBy(i => i.SortOrder)
                    .Select(i => new CompanyFolioItemDTO
                    {
                        Id = i.Id,
                        ChargeDate = i.ChargeDate,
                        ChargeDescription = i.ChargeDescription,
                        ReferenceNumber = i.ReferenceNumber,
                        Amount = i.Amount,
                        SortOrder = i.SortOrder,
                    }).ToList(),
            })
            .ToListAsync(cancellationToken);

        return new CommandResult<List<CompanyFolioTransactionDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = transactions
        };
    }
}
