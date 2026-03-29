using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Website;

public record DeleteServiceItemCommand(int Id) : IRequest<CommandResult<bool>>;

public class DeleteServiceItemCommandHandler
    : IRequestHandler<DeleteServiceItemCommand, CommandResult<bool>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public DeleteServiceItemCommandHandler(
        AppDbContext context,
        IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<bool>> Handle(
        DeleteServiceItemCommand request,
        CancellationToken cancellationToken)
    {
        var service = await _context.ServiceItems
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (service is null)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Service item not found."]
            };
        }

        _context.ServiceItems.Remove(service);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.ServiceItemDeleted,
            nameof(ServiceItem),
            request.Id);

        return new CommandResult<bool>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Service item deleted successfully.",
            Response = true
        };
    }
}
