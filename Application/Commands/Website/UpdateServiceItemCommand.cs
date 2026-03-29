using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Website;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Website;

public record UpdateServiceItemCommand(int Id, UpdateServiceItemDTO Service)
    : IRequest<CommandResult<ServiceItemDTO>>;

public class UpdateServiceItemCommandHandler
    : IRequestHandler<UpdateServiceItemCommand, CommandResult<ServiceItemDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public UpdateServiceItemCommandHandler(
        AppDbContext context,
        IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<ServiceItemDTO>> Handle(
        UpdateServiceItemCommand request,
        CancellationToken cancellationToken)
    {
        var service = await _context.ServiceItems
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (service is null)
        {
            return new CommandResult<ServiceItemDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Service item not found."]
            };
        }

        var dto = request.Service;
        service.Title = dto.Title.Trim();
        service.Description = dto.Description?.Trim();
        service.IconName = dto.IconName?.Trim();
        service.ImageUrl = dto.ImageUrl?.Trim();
        service.SortOrder = dto.SortOrder;
        service.IsActive = dto.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.ServiceItemUpdated,
            nameof(ServiceItem),
            service.Id);

        return new CommandResult<ServiceItemDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Service item updated successfully.",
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
