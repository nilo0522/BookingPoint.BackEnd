using System.Net;
using HotelBooking.API.Common.Abstractions;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Models.DTO.CompanyFolios;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.CompanyFolios;

public record UpdateTransactionCommand(int FolioId, int TransactionId, UpdateCompanyFolioTransactionDTO Dto)
    : IRequest<CommandResult<CompanyFolioTransactionDTO>>;

public class UpdateTransactionCommandHandler
    : IRequestHandler<UpdateTransactionCommand, CommandResult<CompanyFolioTransactionDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IDateTimeProvider _dateTime;

    public UpdateTransactionCommandHandler(AppDbContext context, IDateTimeProvider dateTime)
    {
        _context = context;
        _dateTime = dateTime;
    }

    public async Task<CommandResult<CompanyFolioTransactionDTO>> Handle(
        UpdateTransactionCommand request,
        CancellationToken cancellationToken)
    {
        var transaction = await _context.CompanyFolioTransactions
            .Include(t => t.Items)
            .FirstOrDefaultAsync(
                t => t.Id == request.TransactionId && t.CompanyFolioId == request.FolioId,
                cancellationToken);

        if (transaction is null)
        {
            return new CommandResult<CompanyFolioTransactionDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Transaction not found."]
            };
        }

        var dto = request.Dto;

        transaction.CheckInDate = dto.CheckInDate;
        transaction.CheckOutDate = dto.CheckOutDate;
        transaction.RoomName = dto.RoomName?.Trim();
        transaction.NumberOfGuests = dto.NumberOfGuests;
        transaction.BillingArrangement = dto.BillingArrangement?.Trim();
        transaction.Remarks = dto.Remarks?.Trim();
        transaction.LessDeposit = dto.LessDeposit;
        transaction.IncidentalFee = dto.IncidentalFee;
        transaction.UpdatedAt = _dateTime.UtcNow;

        // Replace items
        _context.CompanyFolioItems.RemoveRange(transaction.Items);
        transaction.Items.Clear();

        var sortOrder = 0;
        foreach (var item in dto.Items)
        {
            transaction.Items.Add(new CompanyFolioItem
            {
                CompanyFolioId = request.FolioId,
                ChargeDate = item.ChargeDate,
                ChargeDescription = item.ChargeDescription.Trim(),
                ReferenceNumber = item.ReferenceNumber?.Trim(),
                Amount = item.Amount,
                SortOrder = item.SortOrder > 0 ? item.SortOrder : sortOrder++,
            });
        }

        // Recompute totals
        var subtotal = dto.Items.Sum(i => i.Amount);
        var serviceCharge = Math.Round(subtotal * 0.10m, 2);
        var vatAmount = Math.Round((subtotal + serviceCharge) * 0.12m, 2);
        var total = subtotal + serviceCharge + vatAmount;
        var amountPayable = total - dto.LessDeposit + dto.IncidentalFee;

        transaction.Subtotal = subtotal;
        transaction.ServiceCharge = serviceCharge;
        transaction.VatAmount = vatAmount;
        transaction.Total = total;
        transaction.AmountPayable = amountPayable;

        // Recalculate folio-level totals
        var folio = await _context.CompanyFolios
            .FirstOrDefaultAsync(f => f.Id == request.FolioId, cancellationToken);

        if (folio is not null)
        {
            var allTransactions = await _context.CompanyFolioTransactions
                .Where(t => t.CompanyFolioId == request.FolioId && t.Id != request.TransactionId)
                .ToListAsync(cancellationToken);

            folio.Subtotal = allTransactions.Sum(t => t.Subtotal) + subtotal;
            folio.ServiceCharge = allTransactions.Sum(t => t.ServiceCharge) + serviceCharge;
            folio.VatAmount = allTransactions.Sum(t => t.VatAmount) + vatAmount;
            folio.Total = allTransactions.Sum(t => t.Total) + total;
            folio.LessDeposit = allTransactions.Sum(t => t.LessDeposit) + dto.LessDeposit;
            folio.IncidentalFee = allTransactions.Sum(t => t.IncidentalFee) + dto.IncidentalFee;
            folio.AmountPayable = allTransactions.Sum(t => t.AmountPayable) + amountPayable;
            folio.UpdatedAt = _dateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return new CommandResult<CompanyFolioTransactionDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Response = new CompanyFolioTransactionDTO
            {
                Id = transaction.Id,
                CompanyFolioId = transaction.CompanyFolioId,
                TransactionNumber = transaction.TransactionNumber,
                CheckInDate = transaction.CheckInDate,
                CheckOutDate = transaction.CheckOutDate,
                NumberOfGuests = transaction.NumberOfGuests,
                RoomName = transaction.RoomName,
                BillingArrangement = transaction.BillingArrangement,
                Remarks = transaction.Remarks,
                LessDeposit = transaction.LessDeposit,
                IncidentalFee = transaction.IncidentalFee,
                Subtotal = transaction.Subtotal,
                ServiceCharge = transaction.ServiceCharge,
                VatAmount = transaction.VatAmount,
                Total = transaction.Total,
                AmountPayable = transaction.AmountPayable,
                CreatedAt = transaction.CreatedAt,
                UpdatedAt = transaction.UpdatedAt,
                Items = transaction.Items.Select(i => new CompanyFolioItemDTO
                {
                    Id = i.Id,
                    ChargeDate = i.ChargeDate,
                    ChargeDescription = i.ChargeDescription,
                    ReferenceNumber = i.ReferenceNumber,
                    Amount = i.Amount,
                    SortOrder = i.SortOrder,
                }).ToList(),
            }
        };
    }
}
