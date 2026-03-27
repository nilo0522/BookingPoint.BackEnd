using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Amenities;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Amenities;

public record UpdateAmenityCommand(int Id, UpdateAmenityDTO Amenity)
    : IRequest<CommandResult<AmenityDTO>>;

public class UpdateAmenityCommandHandler
    : IRequestHandler<UpdateAmenityCommand, CommandResult<AmenityDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;
    private readonly ILogger<UpdateAmenityCommandHandler> _logger;

    public UpdateAmenityCommandHandler(
        AppDbContext context,
        IAuditService audit,
        ILogger<UpdateAmenityCommandHandler> logger)
    {
        _context = context;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<AmenityDTO>> Handle(
        UpdateAmenityCommand request,
        CancellationToken cancellationToken)
    {
        var amenity = await _context.Amenities
            .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

        if (amenity is null)
        {
            return new CommandResult<AmenityDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Amenity not found."]
            };
        }

        amenity.Name = request.Amenity.Name;
        amenity.Icon = request.Amenity.Icon;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Amenity #{Id} updated: {Name}", amenity.Id, amenity.Name);

        await _audit.LogAsync(
            AuditActionType.AmenityUpdated,
            nameof(Domain.Entities.Amenity),
            amenity.Id);

        return new CommandResult<AmenityDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Amenity updated successfully.",
            Response = new AmenityDTO
            {
                Id = amenity.Id,
                Name = amenity.Name,
                Icon = amenity.Icon
            }
        };
    }
}
