using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Website;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;

namespace HotelBooking.API.Application.Commands.Website;

public record CreateSocialLinkCommand(CreateSocialLinkDTO Link)
    : IRequest<CommandResult<SocialLinkDTO>>;

public class CreateSocialLinkCommandHandler
    : IRequestHandler<CreateSocialLinkCommand, CommandResult<SocialLinkDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public CreateSocialLinkCommandHandler(
        AppDbContext context,
        IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<SocialLinkDTO>> Handle(
        CreateSocialLinkCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Link;

        var link = new SocialLink
        {
            Platform = dto.Platform.Trim(),
            Url = dto.Url.Trim(),
            IsActive = dto.IsActive,
            SortOrder = dto.SortOrder,
        };

        _context.SocialLinks.Add(link);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.SocialLinkCreated,
            nameof(SocialLink),
            link.Id);

        return new CommandResult<SocialLinkDTO>
        {
            StatusCode = HttpStatusCode.Created,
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
