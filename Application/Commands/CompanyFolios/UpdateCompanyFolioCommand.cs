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

        // Update only the basic guest/company info fields
        folio.GuestName = dto.GuestName.Trim();
        folio.CompanyName = dto.CompanyName.Trim();
        folio.ContactNumber = dto.ContactNumber?.Trim();
        folio.Address = dto.Address?.Trim();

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
                Items = new List<CompanyFolioItemDTO>()
            }
        };
    }
}
