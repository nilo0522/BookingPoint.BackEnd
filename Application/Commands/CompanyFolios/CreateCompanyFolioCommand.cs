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

        // Only assign CreatedByUserId if the user actually exists in the DB
        var resolvedUserId = _currentUser.UserId;
        if (resolvedUserId != null)
        {
            var userExists = await _context.Users
                .AnyAsync(u => u.Id == resolvedUserId, cancellationToken);
            if (!userExists) resolvedUserId = null;
        }

        // Create the folio shell — totals start at zero,
        // they are recalculated when transactions are added.
        var folio = new CompanyFolio
        {
            FolioNumber = folioNumber,
            GuestName = dto.GuestName.Trim(),
            NumberOfGuests = 0,
            CompanyName = dto.CompanyName.Trim(),
            ContactNumber = dto.ContactNumber?.Trim(),
            Address = dto.Address?.Trim(),
            BillingArrangement = null,
            Remarks = null,
            Subtotal = 0,
            ServiceCharge = 0,
            VatAmount = 0,
            Total = 0,
            LessDeposit = 0,
            IncidentalFee = 0,
            AmountPayable = 0,
            CreatedByUserId = resolvedUserId,
        };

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
            Items = new List<CompanyFolioItemDTO>()
        };
    }
}
