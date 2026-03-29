using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Website;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Website;

public record GetAllServiceItemsQuery : IRequest<CommandResult<List<ServiceItemDTO>>>;

public class GetAllServiceItemsQueryHandler
    : IRequestHandler<GetAllServiceItemsQuery, CommandResult<List<ServiceItemDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllServiceItemsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<List<ServiceItemDTO>>> Handle(
        GetAllServiceItemsQuery request,
        CancellationToken cancellationToken)
    {
        var services = await _context.ServiceItems
            .AsNoTracking()
            .OrderBy(s => s.SortOrder)
            .Select(s => new ServiceItemDTO
            {
                Id = s.Id,
                Title = s.Title,
                Description = s.Description,
                IconName = s.IconName,
                ImageUrl = s.ImageUrl,
                SortOrder = s.SortOrder,
                IsActive = s.IsActive,
            })
            .ToListAsync(cancellationToken);

        return new CommandResult<List<ServiceItemDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = services
        };
    }
}
