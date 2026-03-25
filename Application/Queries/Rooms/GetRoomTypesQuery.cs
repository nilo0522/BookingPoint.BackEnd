using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Rooms;

public record GetRoomTypesQuery : IRequest<CommandResult<List<RoomTypeDTO>>>;

public class GetRoomTypesQueryHandler
    : IRequestHandler<GetRoomTypesQuery, CommandResult<List<RoomTypeDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetRoomTypesQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<List<RoomTypeDTO>>> Handle(
        GetRoomTypesQuery request,
        CancellationToken cancellationToken)
    {
        var types = await _context.RoomTypes
            .AsNoTracking()
            .OrderBy(rt => rt.Name)
            .Select(rt => new RoomTypeDTO
            {
                Id = rt.Id,
                Name = rt.Name,
                Description = rt.Description
            })
            .ToListAsync(cancellationToken);

        return new CommandResult<List<RoomTypeDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = types
        };
    }
}
