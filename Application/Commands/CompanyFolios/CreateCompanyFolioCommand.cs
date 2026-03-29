using System.Net;
using HotelBooking.API.Common.Abstractions;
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

public record CreateCompanyFolioCommand(CreateCompanyFolioDTO Folio)
    : IRequest<CommandResult<CompanyFolioDetailDTO>>;

public class CreateCompanyFolioCommandHandler
    : IRequestHandler<CreateCompanyFolioCommand, CommandResult<CompanyFolioDetailDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeProvider _dateTime;
    private readonly IAuditService _audit;

    public CreateCompanyFolioCommandHandler(
        AppDbContext context,
        ICurrentUserService currentUser,
        IDateTimeProvider dateTime,
        IAuditService audit)
    {
        _context = context;
        _currentUser = currentUser;
        _dateTime = dateTime;
        _audit = audit;
    }

    public async Task<CommandResult<CompanyFolioDetailDTO>> Handle(
        CreateCompanyFolioCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Folio;

        // Generate folio number: CF-YYYYMMDD-XXXX
        var today = _dateTime.UtcNow.ToString("yyyyMMdd");
        var countToday = await _context.CompanyFolios
            .CountAsync(
                f => f.FolioNumber.StartsWith($"CF-{today}"),
                cancellationToken);
        var folioNumber = $"CF-{today}-{(countToday + 1):D4}";

        // Compute totals from items
        var subtotal = dto.Items.Sum(i => i.Amount);
        var serviceCharge = Math.Round(subtotal * 0.10m, 2);
        var vatAmount = Math.Round((subtotal + serviceCharge) * 0.12m, 2);
        var total = subtotal + serviceCharge + vatAmount;
        var amountPayable = total - dto.LessDeposit + dto.IncidentalFee;

        var folio = new CompanyFolio
        {
            FolioNumber = folioNumber,
            GuestName = dto.GuestName.Trim(),
            NumberOfGuests = dto.NumberOfGuests,
            CompanyName = dto.CompanyName.Trim(),
            ContactNumber = dto.ContactNumber?.Trim(),
            Address = dto.Address?.Trim(),
            BillingArrangement = dto.BillingArrangement?.Trim(),
            Remarks = dto.Remarks?.Trim(),
            Subtotal = subtotal,
            ServiceCharge = serviceCharge,
            VatAmount = vatAmount,
            Total = total,
            LessDeposit = dto.LessDeposit,
            IncidentalFee = dto.IncidentalFee,
            AmountPayable = amountPayable,
            CreatedByUserId = _currentUser.UserId,
        };

        // Map items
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

        _context.CompanyFolios.Add(folio);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.CompanyFolioCreated,
            nameof(CompanyFolio),
            folio.Id,
            $"Folio {folioNumber} for {dto.CompanyName}");

        // Resolve creator name
        var creatorName = await ResolveCreatorName(
            folio.CreatedByUserId, cancellationToken);

        return new CommandResult<CompanyFolioDetailDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Response = MapToDetail(folio, creatorName)
        };
    }

    private async Task<string?> ResolveCreatorName(
        string? userId,
        CancellationToken ct)
    {
        if (string.IsNullOrEmpty(userId)) return null;

        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, ct);

        return user is not null
            ? $"{user.FirstName} {user.LastName}".Trim()
            : null;
    }

    private static CompanyFolioDetailDTO MapToDetail(
        CompanyFolio f, string? creatorName)
    {
        return new CompanyFolioDetailDTO
        {
            Id = f.Id,
            FolioNumber = f.FolioNumber,
            GuestName = f.GuestName,
            NumberOfGuests = f.NumberOfGuests,
            CompanyName = f.CompanyName,
            ContactNumber = f.ContactNumber,
            Address = f.Address,
            BillingArrangement = f.BillingArrangement,
            Remarks = f.Remarks,
            Subtotal = f.Subtotal,
            ServiceCharge = f.ServiceCharge,
            VatAmount = f.VatAmount,
            Total = f.Total,
            LessDeposit = f.LessDeposit,
            IncidentalFee = f.IncidentalFee,
            AmountPayable = f.AmountPayable,
            CreatedByUserId = f.CreatedByUserId,
            CreatedByName = creatorName,
            CreatedAt = f.CreatedAt,
            UpdatedAt = f.UpdatedAt,
            Items = f.Items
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
        };
    }
}
