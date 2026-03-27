using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Amenities;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Amenities;

public record GetAllAmenitiesQuery : IRequest<CommandResult<List<AmenityDTO>>>;

public class GetAllAmenitiesQueryHandler
    : IRequestHandler<GetAllAmenitiesQuery, CommandResult<List<AmenityDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllAmenitiesQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<List<AmenityDTO>>> Handle(
        GetAllAmenitiesQuery request,
        CancellationToken cancellationToken)
    {
        var amenities = await _context.Amenities
            .AsNoTracking()
            .OrderBy(a => a.Name)
            .Select(a => new AmenityDTO
            {
                Id = a.Id,
                Name = a.Name,
                Icon = a.Icon
            })
            .ToListAsync(cancellationToken);

        return new CommandResult<List<AmenityDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = amenities
        };
    }
}
