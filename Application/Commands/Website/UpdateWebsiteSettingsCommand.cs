using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Website;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Website;

public record UpdateWebsiteSettingsCommand(UpdateWebsiteSettingsDTO Settings)
    : IRequest<CommandResult<WebsiteSettingsDTO>>;

public class UpdateWebsiteSettingsCommandHandler
    : IRequestHandler<UpdateWebsiteSettingsCommand, CommandResult<WebsiteSettingsDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public UpdateWebsiteSettingsCommandHandler(
        AppDbContext context,
        IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<WebsiteSettingsDTO>> Handle(
        UpdateWebsiteSettingsCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Settings;

        var settings = await _context.WebsiteSettings
            .FirstOrDefaultAsync(cancellationToken);

        if (settings is null)
        {
            settings = new WebsiteSetting
            {
                HotelName = dto.HotelName.Trim(),
                Description = dto.Description?.Trim(),
                Address = dto.Address?.Trim(),
                ContactNumber = dto.ContactNumber?.Trim(),
                Email = dto.Email?.Trim(),
                LogoUrl = dto.LogoUrl?.Trim(),
                SecondaryLogoUrl = dto.SecondaryLogoUrl?.Trim(),
            };
            _context.WebsiteSettings.Add(settings);
        }
        else
        {
            settings.HotelName = dto.HotelName.Trim();
            settings.Description = dto.Description?.Trim();
            settings.Address = dto.Address?.Trim();
            settings.ContactNumber = dto.ContactNumber?.Trim();
            settings.Email = dto.Email?.Trim();
            settings.LogoUrl = dto.LogoUrl?.Trim();
            settings.SecondaryLogoUrl = dto.SecondaryLogoUrl?.Trim();
        }

        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.WebsiteSettingsUpdated,
            nameof(WebsiteSetting),
            settings.Id);

        return new CommandResult<WebsiteSettingsDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Website settings updated successfully.",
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
