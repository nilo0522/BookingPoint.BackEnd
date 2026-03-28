using System.Net;
using System.Text.Json;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Amenities;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Application.Commands.Rooms;

public record CreateRoomWithImagesCommand(CreateRoomWithImagesRequest Request)
    : IRequest<CommandResult<AdminRoomDTO>>;

public sealed class CreateRoomWithImagesCommandHandler
    : IRequestHandler<CreateRoomWithImagesCommand, CommandResult<AdminRoomDTO>>,
      IMediatorHandler
{
    private readonly AppDbContext _context;
    private readonly IFileUploadService _upload;
    private readonly IAuditService _audit;
    private readonly ILogger<CreateRoomWithImagesCommandHandler> _logger;

    private static readonly JsonSerializerOptions _jsonOpts =
        new() { PropertyNameCaseInsensitive = true };

    public CreateRoomWithImagesCommandHandler(
        AppDbContext context,
        IFileUploadService upload,
        IAuditService audit,
        ILogger<CreateRoomWithImagesCommandHandler> logger)
    {
        _context = context;
        _upload = upload;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<AdminRoomDTO>> Handle(
        CreateRoomWithImagesCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Request;

        // ── Validate hotel ────────────────────────────────────────────────────
        var hotelExists = await _context.Hotels
            .AsNoTracking()
            .AnyAsync(h => h.Id == dto.HotelId, cancellationToken);

        if (!hotelExists)
            return Fail("Hotel not found.");

        // ── Validate room type ────────────────────────────────────────────────
        var roomType = await _context.RoomTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(rt => rt.Id == dto.RoomTypeId, cancellationToken);

        if (roomType is null)
            return Fail("Room type not found.");

        // ── Parse amenity IDs ─────────────────────────────────────────────────
        List<int>? amenityIds = null;
        if (!string.IsNullOrWhiteSpace(dto.AmenityIds))
        {
            try { amenityIds = JsonSerializer.Deserialize<List<int>>(dto.AmenityIds, _jsonOpts); }
            catch { return Fail("Invalid amenityIds JSON format. Expected an array of integers."); }
        }

        // ── Parse URL-based images ────────────────────────────────────────────
        List<CreateRoomImageDTO>? urlImages = null;
        if (!string.IsNullOrWhiteSpace(dto.ImageUrls))
        {
            try { urlImages = JsonSerializer.Deserialize<List<CreateRoomImageDTO>>(dto.ImageUrls, _jsonOpts); }
            catch { return Fail("Invalid imageUrls JSON format."); }
        }

        // ── Create room ───────────────────────────────────────────────────────
        var room = new Room
        {
            HotelId = dto.HotelId,
            RoomTypeId = dto.RoomTypeId,
            Name = dto.Name,
            Description = dto.Description,
            PricePerNight = dto.PricePerNight,
            MaxGuests = dto.MaxGuests,
            BedSize = dto.BedSize,
            RoomSize = dto.RoomSize,
            Floor = dto.Floor,
            Inclusions = dto.Inclusions,
            Status = RoomStatus.Available
        };

        await _context.Rooms.AddAsync(room, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // ── Save images (files + URLs) ────────────────────────────────────────
        List<RoomImage> images = [];
        var uploadErrors = new List<string>();

        try
        {
            images = await _upload.ResolveRoomImagesAsync(
                room.Id, room.Name, dto.Files, urlImages, cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            uploadErrors.Add(ex.Message);
        }

        if (images.Count > 0)
        {
            await _context.RoomImages.AddRangeAsync(images, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // ── Add amenities ─────────────────────────────────────────────────────
        var amenityDtos = new List<AmenityDTO>();
        if (amenityIds is { Count: > 0 })
        {
            var amenities = await _context.Amenities
                .Where(a => amenityIds.Contains(a.Id))
                .ToListAsync(cancellationToken);

            var roomAmenities = amenities.Select(a => new RoomAmenity
            {
                RoomId = room.Id,
                AmenityId = a.Id
            }).ToList();

            await _context.RoomAmenities.AddRangeAsync(roomAmenities, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            amenityDtos = amenities.Select(a => new AmenityDTO
            {
                Id = a.Id,
                Name = a.Name,
                Icon = a.Icon
            }).ToList();
        }

        _logger.LogInformation("Room #{RoomId} created with images: {RoomName}", room.Id, room.Name);

        await _audit.LogAsync(AuditActionType.RoomCreated, nameof(Room), room.Id);

        var sortedImages = images
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.SortOrder)
            .ToList();

        var result = new CommandResult<AdminRoomDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Message = "Room created successfully.",
            Response = new AdminRoomDTO
            {
                Id = room.Id,
                HotelId = room.HotelId,
                RoomTypeId = room.RoomTypeId,
                Name = room.Name,
                Description = room.Description,
                PricePerNight = room.PricePerNight,
                MaxGuests = room.MaxGuests,
                Status = room.Status.ToString(),
                RoomTypeName = roomType.Name,
                BedSize = room.BedSize,
                RoomSize = room.RoomSize,
                Floor = room.Floor,
                Inclusions = room.Inclusions,
                ImageUrl = sortedImages.Select(i => i.Url).FirstOrDefault(),
                Images = sortedImages.Select(i => new RoomImageDTO
                {
                    Id = i.Id,
                    Url = i.Url,
                    AltText = i.AltText,
                    SortOrder = i.SortOrder,
                    IsPrimary = i.IsPrimary
                }).ToList(),
                Amenities = amenityDtos,
                CreatedAt = room.CreatedAt
            }
        };

        if (uploadErrors.Count > 0)
            result.Errors = uploadErrors;

        return result;
    }

    private static CommandResult<AdminRoomDTO> Fail(string message) =>
        new() { StatusCode = HttpStatusCode.BadRequest, Errors = [message] };
}
