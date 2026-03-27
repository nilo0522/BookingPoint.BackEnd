using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Amenities;

public record DeleteAmenityCommand(int Id) : IRequest<CommandResult<bool>>;

public class DeleteAmenityCommandHandler
    : IRequestHandler<DeleteAmenityCommand, CommandResult<bool>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;
    private readonly ILogger<DeleteAmenityCommandHandler> _logger;

    public DeleteAmenityCommandHandler(
        AppDbContext context,
        IAuditService audit,
        ILogger<DeleteAmenityCommandHandler> logger)
    {
        _context = context;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<bool>> Handle(
        DeleteAmenityCommand request,
        CancellationToken cancellationToken)
    {
        var amenity = await _context.Amenities
            .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

        if (amenity is null)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Amenity not found."]
            };
        }

        // Remove join table entries first
        var roomAmenities = await _context.RoomAmenities
            .Where(ra => ra.AmenityId == request.Id)
            .ToListAsync(cancellationToken);

        _context.RoomAmenities.RemoveRange(roomAmenities);
        _context.Amenities.Remove(amenity);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Amenity #{Id} deleted", request.Id);

        await _audit.LogAsync(
            AuditActionType.AmenityDeleted,
            nameof(Domain.Entities.Amenity),
            request.Id);

        return new CommandResult<bool>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Amenity deleted successfully.",
            Response = true
        };
    }
}
