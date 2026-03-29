using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.CompanyFolios;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using HotelBooking.API.Services.AuthServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.CompanyFolios;

public record UpdateCompanyFolioCommand(int Id, UpdateCompanyFolioDTO Folio)
    : IRequest<CommandResult<CompanyFolioDetailDTO>>;

public class UpdateCompanyFolioCommandHandler
    : IRequestHandler<UpdateCompanyFolioCommand, CommandResult<CompanyFolioDetailDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditService _audit;

    public UpdateCompanyFolioCommandHandler(
        AppDbContext context,
        ICurrentUserService currentUser,
        IAuditService audit)
    {
        _context = context;
        _currentUser = currentUser;
        _audit = audit;
    }

    public async Task<CommandResult<CompanyFolioDetailDTO>> Handle(
        UpdateCompanyFolioCommand request,
        CancellationToken cancellationToken)
    {
        var folio = await _context.CompanyFolios
            .Include(f => f.Items)
            .FirstOrDefaultAsync(
                f => f.Id == request.Id,
                cancellationToken);

        if (folio is null)
        {
            return new CommandResult<CompanyFolioDetailDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Folio not found."]
            };
        }

        var dto = request.Folio;

        // Update scalar fields
        folio.GuestName = dto.GuestName.Trim();
        folio.NumberOfGuests = dto.NumberOfGuests;
        folio.CompanyName = dto.CompanyName.Trim();
        folio.ContactNumber = dto.ContactNumber?.Trim();
        folio.Address = dto.Address?.Trim();
        folio.BillingArrangement = dto.BillingArrangement?.Trim();
        folio.Remarks = dto.Remarks?.Trim();
        folio.LessDeposit = dto.LessDeposit;
        folio.IncidentalFee = dto.IncidentalFee;

        // Replace items — remove old, add new
        _context.CompanyFolioItems.RemoveRange(folio.Items);

        var sortOrder = 0;
        foreach (var item in dto.Items)
        {
            folio.Items.Add(new CompanyFolioItem
            {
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

        folio.Subtotal = subtotal;
        folio.ServiceCharge = serviceCharge;
        folio.VatAmount = vatAmount;
        folio.Total = total;
        folio.AmountPayable = amountPayable;

        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.CompanyFolioUpdated,
            nameof(CompanyFolio),
            folio.Id,
            $"Folio {folio.FolioNumber} updated");

        // Resolve creator name
        string? creatorName = null;
        if (!string.IsNullOrEmpty(folio.CreatedByUserId))
        {
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    u => u.Id == folio.CreatedByUserId, cancellationToken);

            creatorName = user is not null
                ? $"{user.FirstName} {user.LastName}".Trim()
                : null;
        }

        return new CommandResult<CompanyFolioDetailDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Response = new CompanyFolioDetailDTO
            {
                Id = folio.Id,
                FolioNumber = folio.FolioNumber,
                GuestName = folio.GuestName,
                NumberOfGuests = folio.NumberOfGuests,
                CompanyName = folio.CompanyName,
                ContactNumber = folio.ContactNumber,
                Address = folio.Address,
                BillingArrangement = folio.BillingArrangement,
                Remarks = folio.Remarks,
                Subtotal = folio.Subtotal,
                ServiceCharge = folio.ServiceCharge,
                VatAmount = folio.VatAmount,
                Total = folio.Total,
                LessDeposit = folio.LessDeposit,
                IncidentalFee = folio.IncidentalFee,
                AmountPayable = folio.AmountPayable,
                CreatedByUserId = folio.CreatedByUserId,
                CreatedByName = creatorName,
                CreatedAt = folio.CreatedAt,
                UpdatedAt = folio.UpdatedAt,
                Items = folio.Items
                    .OrderBy(i => i.SortOrder)
                    .Select(i => new CompanyFolioItemDTO
                    {
                        Id = i.Id,
                        ChargeDate = i.ChargeDate,
                        ChargeDescription = i.ChargeDescription,
                        ReferenceNumber = i.ReferenceNumber,
                        Amount = i.Amount,
                        SortOrder = i.SortOrder,
                    })
                    .ToList()
            }
        };
    }
}
