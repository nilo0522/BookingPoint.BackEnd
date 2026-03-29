using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Website;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Website;

public record GetAllFeaturedRoomsQuery : IRequest<CommandResult<List<FeaturedRoomDTO>>>;

public class GetAllFeaturedRoomsQueryHandler
    : IRequestHandler<GetAllFeaturedRoomsQuery, CommandResult<List<FeaturedRoomDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllFeaturedRoomsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<List<FeaturedRoomDTO>>> Handle(
        GetAllFeaturedRoomsQuery request,
        CancellationToken cancellationToken)
    {
        var rooms = await _context.FeaturedRooms
            .AsNoTracking()
            .Include(f => f.Room)
                .ThenInclude(r => r.RoomType)
            .Include(f => f.Room)
                .ThenInclude(r => r.Images)
            .OrderBy(f => f.SortOrder)
            .Select(f => new FeaturedRoomDTO
            {
                Id = f.Id,
                RoomId = f.RoomId,
                RoomName = f.Room.Name,
                RoomTypeName = f.Room.RoomType != null ? f.Room.RoomType.Name : null,
                BasePrice = f.Room.PricePerNight,
                ImageUrl = f.Room.Images.FirstOrDefault() != null
                    ? f.Room.Images.FirstOrDefault()!.Url : null,
                SortOrder = f.SortOrder,
            })
            .ToListAsync(cancellationToken);

        return new CommandResult<List<FeaturedRoomDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = rooms
        };
    }
}
