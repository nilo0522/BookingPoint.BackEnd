using System.Net;
using HotelBooking.API.Common.Abstractions;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Models.DTO.CompanyFolios;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.CompanyFolios;

public record CreateTransactionCommand(int FolioId, CreateCompanyFolioTransactionDTO Dto)
    : IRequest<CommandResult<CompanyFolioTransactionDTO>>;

public class CreateTransactionCommandHandler
    : IRequestHandler<CreateTransactionCommand, CommandResult<CompanyFolioTransactionDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IDateTimeProvider _dateTime;

    public CreateTransactionCommandHandler(AppDbContext context, IDateTimeProvider dateTime)
    {
        _context = context;
        _dateTime = dateTime;
    }

    public async Task<CommandResult<CompanyFolioTransactionDTO>> Handle(
        CreateTransactionCommand request,
        CancellationToken cancellationToken)
    {
        var folio = await _context.CompanyFolios
            .FirstOrDefaultAsync(f => f.Id == request.FolioId, cancellationToken);

        if (folio is null)
        {
            return new CommandResult<CompanyFolioTransactionDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Folio not found."]
            };
        }

        var dto = request.Dto;

        // Assign next sequential transaction number within this folio
        var maxNumber = await _context.CompanyFolioTransactions
            .Where(t => t.CompanyFolioId == request.FolioId)
            .MaxAsync(t => (int?)t.TransactionNumber, cancellationToken) ?? 0;

        var subtotal = dto.Items.Sum(i => i.Amount);
        var serviceCharge = Math.Round(subtotal * 0.10m, 2);
        var vatAmount = Math.Round((subtotal + serviceCharge) * 0.12m, 2);
        var total = subtotal + serviceCharge + vatAmount;
        var amountPayable = total - dto.LessDeposit + dto.IncidentalFee;

        var transaction = new CompanyFolioTransaction
        {
            CompanyFolioId = request.FolioId,
            TransactionNumber = maxNumber + 1,
            CheckInDate = dto.CheckInDate,
            CheckOutDate = dto.CheckOutDate,
            RoomName = dto.RoomName?.Trim(),
            NumberOfGuests = dto.NumberOfGuests,
            BillingArrangement = dto.BillingArrangement?.Trim(),
            Remarks = dto.Remarks?.Trim(),
            LessDeposit = dto.LessDeposit,
            IncidentalFee = dto.IncidentalFee,
            Subtotal = subtotal,
            ServiceCharge = serviceCharge,
            VatAmount = vatAmount,
            Total = total,
            AmountPayable = amountPayable,
        };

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

        _context.CompanyFolioTransactions.Add(transaction);

        // Recalculate folio-level totals as sum of all transactions
        var allTransactions = await _context.CompanyFolioTransactions
            .Where(t => t.CompanyFolioId == request.FolioId)
            .ToListAsync(cancellationToken);

        folio.Subtotal = allTransactions.Sum(t => t.Subtotal) + subtotal;
        folio.ServiceCharge = allTransactions.Sum(t => t.ServiceCharge) + serviceCharge;
        folio.VatAmount = allTransactions.Sum(t => t.VatAmount) + vatAmount;
        folio.Total = allTransactions.Sum(t => t.Total) + total;
        folio.LessDeposit = allTransactions.Sum(t => t.LessDeposit) + dto.LessDeposit;
        folio.IncidentalFee = allTransactions.Sum(t => t.IncidentalFee) + dto.IncidentalFee;
        folio.AmountPayable = allTransactions.Sum(t => t.AmountPayable) + amountPayable;
        folio.UpdatedAt = _dateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return new CommandResult<CompanyFolioTransactionDTO>
        {
            StatusCode = HttpStatusCode.Created,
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
