using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Amenities;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;

namespace HotelBooking.API.Application.Commands.Amenities;

public record CreateAmenityCommand(CreateAmenityDTO Amenity)
    : IRequest<CommandResult<AmenityDTO>>;

public class CreateAmenityCommandHandler
    : IRequestHandler<CreateAmenityCommand, CommandResult<AmenityDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;
    private readonly ILogger<CreateAmenityCommandHandler> _logger;

    public CreateAmenityCommandHandler(
        AppDbContext context,
        IAuditService audit,
        ILogger<CreateAmenityCommandHandler> logger)
    {
        _context = context;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<AmenityDTO>> Handle(
        CreateAmenityCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Amenity;

        var amenity = new Amenity
        {
            Name = dto.Name,
            Icon = dto.Icon
        };

        await _context.Amenities.AddAsync(amenity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Amenity #{Id} created: {Name}", amenity.Id, amenity.Name);

        await _audit.LogAsync(
            AuditActionType.AmenityCreated,
            nameof(Amenity),
            amenity.Id);

        return new CommandResult<AmenityDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Message = "Amenity created successfully.",
            Response = new AmenityDTO
            {
                Id = amenity.Id,
                Name = amenity.Name,
                Icon = amenity.Icon
            }
        };
    }
}
