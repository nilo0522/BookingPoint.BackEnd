using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Website;

public record DeleteSocialLinkCommand(int Id) : IRequest<CommandResult<bool>>;

public class DeleteSocialLinkCommandHandler
    : IRequestHandler<DeleteSocialLinkCommand, CommandResult<bool>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public DeleteSocialLinkCommandHandler(
        AppDbContext context,
        IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<bool>> Handle(
        DeleteSocialLinkCommand request,
        CancellationToken cancellationToken)
    {
        var link = await _context.SocialLinks
            .FirstOrDefaultAsync(l => l.Id == request.Id, cancellationToken);

        if (link is null)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Social link not found."]
            };
        }

        _context.SocialLinks.Remove(link);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.SocialLinkDeleted,
            nameof(SocialLink),
            request.Id);

        return new CommandResult<bool>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Social link deleted successfully.",
            Response = true
        };
    }
}
