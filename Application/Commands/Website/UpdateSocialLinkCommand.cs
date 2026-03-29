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

public record UpdateSocialLinkCommand(int Id, UpdateSocialLinkDTO Link)
    : IRequest<CommandResult<SocialLinkDTO>>;

public class UpdateSocialLinkCommandHandler
    : IRequestHandler<UpdateSocialLinkCommand, CommandResult<SocialLinkDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public UpdateSocialLinkCommandHandler(
        AppDbContext context,
        IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<SocialLinkDTO>> Handle(
        UpdateSocialLinkCommand request,
        CancellationToken cancellationToken)
    {
        var link = await _context.SocialLinks
            .FirstOrDefaultAsync(l => l.Id == request.Id, cancellationToken);

        if (link is null)
        {
            return new CommandResult<SocialLinkDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Social link not found."]
            };
        }

        var dto = request.Link;
        link.Platform = dto.Platform.Trim();
        link.Url = dto.Url.Trim();
        link.IsActive = dto.IsActive;
        link.SortOrder = dto.SortOrder;

        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.SocialLinkUpdated,
            nameof(SocialLink),
            link.Id);

        return new CommandResult<SocialLinkDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Social link updated successfully.",
            Response = new SocialLinkDTO
            {
                Id = link.Id,
                Platform = link.Platform,
                Url = link.Url,
                IsActive = link.IsActive,
                SortOrder = link.SortOrder,
            }
        };
    }
}
