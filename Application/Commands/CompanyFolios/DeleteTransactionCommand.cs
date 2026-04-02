using System.Net;
using HotelBooking.API.Common.Abstractions;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.CompanyFolios;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.CompanyFolios;

public record DeleteTransactionCommand(int FolioId, int TransactionId)
    : IRequest<CommandResult<bool>>;

public class DeleteTransactionCommandHandler
    : IRequestHandler<DeleteTransactionCommand, CommandResult<bool>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IDateTimeProvider _dateTime;

    public DeleteTransactionCommandHandler(AppDbContext context, IDateTimeProvider dateTime)
    {
        _context = context;
        _dateTime = dateTime;
    }

    public async Task<CommandResult<bool>> Handle(
        DeleteTransactionCommand request,
        CancellationToken cancellationToken)
    {
        var transaction = await _context.CompanyFolioTransactions
            .FirstOrDefaultAsync(
                t => t.Id == request.TransactionId && t.CompanyFolioId == request.FolioId,
                cancellationToken);

        if (transaction is null)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Transaction not found."]
            };
        }

        _context.CompanyFolioTransactions.Remove(transaction);

        // Recalculate folio-level totals after removal
        var folio = await _context.CompanyFolios
            .FirstOrDefaultAsync(f => f.Id == request.FolioId, cancellationToken);

        if (folio is not null)
        {
            var remaining = await _context.CompanyFolioTransactions
                .Where(t => t.CompanyFolioId == request.FolioId && t.Id != request.TransactionId)
                .ToListAsync(cancellationToken);

            folio.Subtotal = remaining.Sum(t => t.Subtotal);
            folio.ServiceCharge = remaining.Sum(t => t.ServiceCharge);
            folio.VatAmount = remaining.Sum(t => t.VatAmount);
            folio.Total = remaining.Sum(t => t.Total);
            folio.LessDeposit = remaining.Sum(t => t.LessDeposit);
            folio.IncidentalFee = remaining.Sum(t => t.IncidentalFee);
            folio.AmountPayable = remaining.Sum(t => t.AmountPayable);
            folio.UpdatedAt = _dateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return new CommandResult<bool>
        {
            StatusCode = HttpStatusCode.OK,
            Response = true
        };
    }
}
