using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Website;

public record DeleteHeroSlideCommand(int Id) : IRequest<CommandResult<bool>>;

public class DeleteHeroSlideCommandHandler
    : IRequestHandler<DeleteHeroSlideCommand, CommandResult<bool>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;

    public DeleteHeroSlideCommandHandler(
        AppDbContext context,
        IAuditService audit)
    {
        _context = context;
        _audit = audit;
    }

    public async Task<CommandResult<bool>> Handle(
        DeleteHeroSlideCommand request,
        CancellationToken cancellationToken)
    {
        var slide = await _context.HeroSlides
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (slide is null)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Hero slide not found."]
            };
        }

        _context.HeroSlides.Remove(slide);
        await _context.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditActionType.HeroSlideDeleted,
            nameof(HeroSlide),
            request.Id);

        return new CommandResult<bool>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Hero slide deleted successfully.",
            Response = true
        };
    }
}
