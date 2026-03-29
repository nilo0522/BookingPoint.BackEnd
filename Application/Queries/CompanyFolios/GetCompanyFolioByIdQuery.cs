using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.CompanyFolios;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.CompanyFolios;

public record GetCompanyFolioByIdQuery(int Id)
    : IRequest<CommandResult<CompanyFolioDetailDTO>>;

public class GetCompanyFolioByIdQueryHandler
    : IRequestHandler<GetCompanyFolioByIdQuery, CommandResult<CompanyFolioDetailDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetCompanyFolioByIdQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<CompanyFolioDetailDTO>> Handle(
        GetCompanyFolioByIdQuery request,
        CancellationToken cancellationToken)
    {
        var folio = await _context.CompanyFolios
            .AsNoTracking()
            .Include(f => f.Items.OrderBy(i => i.SortOrder))
            .Include(f => f.CreatedByUser)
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

        var creatorName = folio.CreatedByUser is not null
            ? $"{folio.CreatedByUser.FirstName} {folio.CreatedByUser.LastName}".Trim()
            : null;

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
