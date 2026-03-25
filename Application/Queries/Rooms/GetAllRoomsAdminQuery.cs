using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Queries.Rooms;

public record GetAllRoomsAdminQuery : IRequest<CommandResult<List<AdminRoomDTO>>>;

public class GetAllRoomsAdminQueryHandler
    : IRequestHandler<GetAllRoomsAdminQuery, CommandResult<List<AdminRoomDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;

    public GetAllRoomsAdminQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CommandResult<List<AdminRoomDTO>>> Handle(
        GetAllRoomsAdminQuery request,
        CancellationToken cancellationToken)
    {
        var rooms = await _context.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .Include(r => r.Images.OrderBy(i => i.SortOrder))
            .OrderBy(r => r.Name)
            .Select(r => new AdminRoomDTO
            {
                Id = r.Id,
                HotelId = r.HotelId,
                RoomTypeId = r.RoomTypeId,
                Name = r.Name,
                Description = r.Description,
                PricePerNight = r.PricePerNight,
                MaxGuests = r.MaxGuests,
                Status = r.Status.ToString(),
                RoomTypeName = r.RoomType.Name,
                ImageUrl = r.Images
                    .OrderBy(i => i.SortOrder)
                    .Select(i => i.Url)
                    .FirstOrDefault(),
                CreatedAt = r.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new CommandResult<List<AdminRoomDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Response = rooms
        };
    }
}
