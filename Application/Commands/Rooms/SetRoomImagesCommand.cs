using System.Net;
using System.Text.Json;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Rooms;

public record SetRoomImagesCommand(int RoomId, SetRoomImagesRequest Request)
    : IRequest<CommandResult<List<RoomImageDTO>>>;

public sealed class SetRoomImagesCommandHandler
    : IRequestHandler<SetRoomImagesCommand, CommandResult<List<RoomImageDTO>>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IFileUploadService _upload;
    private readonly IAuditService _audit;
    private readonly ILogger<SetRoomImagesCommandHandler> _logger;

    private static readonly JsonSerializerOptions _jsonOpts =
        new() { PropertyNameCaseInsensitive = true };

    public SetRoomImagesCommandHandler(
        AppDbContext context,
        IFileUploadService upload,
        IAuditService audit,
        ILogger<SetRoomImagesCommandHandler> logger)
    {
        _context = context;
        _upload = upload;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<List<RoomImageDTO>>> Handle(
        SetRoomImagesCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Request;

        var room = await _context.Rooms
            .Include(r => r.Images)
            .FirstOrDefaultAsync(r => r.Id == request.RoomId, cancellationToken);

        if (room is null)
            return new CommandResult<List<RoomImageDTO>>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Room not found."]
            };

        // ── Parse URL-based images ────────────────────────────────────────────
        List<CreateRoomImageDTO>? urlImages = null;
        if (!string.IsNullOrWhiteSpace(dto.ImageUrls))
        {
            try { urlImages = JsonSerializer.Deserialize<List<CreateRoomImageDTO>>(dto.ImageUrls, _jsonOpts); }
            catch
            {
                return new CommandResult<List<RoomImageDTO>>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Errors = ["Invalid imageUrls JSON format."]
                };
            }
        }

        // ── Remove old images ─────────────────────────────────────────────────
        _context.RoomImages.RemoveRange(room.Images);

        // ── Resolve & save new images ─────────────────────────────────────────
        var uploadErrors = new List<string>();
        List<RoomImage> newImages = [];

        try
        {
            newImages = await _upload.ResolveRoomImagesAsync(
                room.Id, room.Name, dto.Files, urlImages, cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            uploadErrors.Add(ex.Message);
        }

        if (newImages.Count == 0 && uploadErrors.Count > 0)
        {
            return new CommandResult<List<RoomImageDTO>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = uploadErrors
            };
        }

        if (newImages.Count > 0)
            await _context.RoomImages.AddRangeAsync(newImages, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Room #{RoomId} images updated: {Count} image(s)", room.Id, newImages.Count);

        await _audit.LogAsync(AuditActionType.RoomUpdated, nameof(Room), room.Id);

        var sorted = newImages
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.SortOrder)
            .Select(i => new RoomImageDTO
            {
                Id = i.Id,
                Url = i.Url,
                AltText = i.AltText,
                SortOrder = i.SortOrder,
                IsPrimary = i.IsPrimary
            })
            .ToList();

        var result = new CommandResult<List<RoomImageDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Message = $"{sorted.Count} image(s) saved successfully.",
            Response = sorted
        };

        if (uploadErrors.Count > 0)
            result.Errors = uploadErrors;

        return result;
    }
}
