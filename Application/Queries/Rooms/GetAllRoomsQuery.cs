using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Rooms;

public record GetAllRoomsQuery : IRequest<CommandResult<List<RoomDTO>>>;

public class GetAllRoomsQueryHandler
    : IRequestHandler<GetAllRoomsQuery, CommandResult<List<RoomDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllRoomsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<List<RoomDTO>>> Handle(
        GetAllRoomsQuery request,
        CancellationToken cancellationToken)
    {
        var rooms = await _context.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .Include(r => r.Images.OrderBy(i => i.SortOrder))
            .Where(r => r.Status == RoomStatus.Available)
            .OrderBy(r => r.PricePerNight)
            .Select(r => new RoomDTO
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                PricePerNight = r.PricePerNight,
                MaxGuests = r.MaxGuests,
                Status = r.Status.ToString(),
                RoomTypeName = r.RoomType.Name,
                ImageUrl = r.Images
                    .OrderBy(i => i.SortOrder)
                    .Select(i => i.Url)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return new CommandResult<List<RoomDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = rooms
        };
    }
}
