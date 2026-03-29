using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Website;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;

namespace HotelBooking.API.Application.Commands.Website;

public record CreateServiceItemCommand(CreateServiceItemDTO Service)
    : IRequest<CommandResult<ServiceItemDTO>>;

public class CreateServiceItemCommandHandler
    : IRequestHandler<CreateServiceItemCommand, CommandResult<ServiceItemDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public CreateServiceItemCommandHandler(
        AppDbContext context,
        IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<ServiceItemDTO>> Handle(
        CreateServiceItemCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Service;

        var service = new ServiceItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim(),
            IconName = dto.IconName?.Trim(),
            ImageUrl = dto.ImageUrl?.Trim(),
            SortOrder = dto.SortOrder,
            IsActive = dto.IsActive,
        };

        _context.ServiceItems.Add(service);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.ServiceItemCreated,
            nameof(ServiceItem),
            service.Id);

        return new CommandResult<ServiceItemDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Response = new ServiceItemDTO
            {
                Id = service.Id,
                Title = service.Title,
                Description = service.Description,
                IconName = service.IconName,
                ImageUrl = service.ImageUrl,
                SortOrder = service.SortOrder,
                IsActive = service.IsActive,
            }
        };
    }
}
