using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Website;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Website;

public record GetAllSocialLinksQuery : IRequest<CommandResult<List<SocialLinkDTO>>>;

public class GetAllSocialLinksQueryHandler
    : IRequestHandler<GetAllSocialLinksQuery, CommandResult<List<SocialLinkDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllSocialLinksQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<List<SocialLinkDTO>>> Handle(
        GetAllSocialLinksQuery request,
        CancellationToken cancellationToken)
    {
        var links = await _context.SocialLinks
            .AsNoTracking()
            .OrderBy(l => l.SortOrder)
            .Select(l => new SocialLinkDTO
            {
                Id = l.Id,
                Platform = l.Platform,
                Url = l.Url,
                IsActive = l.IsActive,
                SortOrder = l.SortOrder,
            })
            .ToListAsync(cancellationToken);

        return new CommandResult<List<SocialLinkDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = links
        };
    }
}
