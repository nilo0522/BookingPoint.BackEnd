using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Website;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Website;

public record GetWebsiteSettingsQuery : IRequest<CommandResult<WebsiteSettingsDTO>>;

public class GetWebsiteSettingsQueryHandler
    : IRequestHandler<GetWebsiteSettingsQuery, CommandResult<WebsiteSettingsDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetWebsiteSettingsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<WebsiteSettingsDTO>> Handle(
        GetWebsiteSettingsQuery request,
        CancellationToken cancellationToken)
    {
        var settings = await _context.WebsiteSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        if (settings is null)
        {
            return new CommandResult<WebsiteSettingsDTO>
            {
                StatusCode = HttpStatusCode.OK,
                Response = new WebsiteSettingsDTO()
            };
        }

        return new CommandResult<WebsiteSettingsDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Response = new WebsiteSettingsDTO
            {
                Id = settings.Id,
                HotelName = settings.HotelName,
                Description = settings.Description,
                Address = settings.Address,
                ContactNumber = settings.ContactNumber,
                Email = settings.Email,
                LogoUrl = settings.LogoUrl,
                SecondaryLogoUrl = settings.SecondaryLogoUrl,
                UpdatedAt = settings.UpdatedAt,
            }
        };
    }
}
