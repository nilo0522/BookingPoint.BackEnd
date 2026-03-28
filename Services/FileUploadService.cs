using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Models.DTO.Rooms;

namespace HotelBooking.API.Services;

public interface IFileUploadService
{
    /// <summary>
    /// Saves an uploaded file to wwwroot/uploads and returns the relative URL (/uploads/xxx.ext).
    /// Throws InvalidOperationException if the file is invalid.
    /// </summary>
    Task<string> SaveImageAsync(IFormFile file, CancellationToken ct = default);

    /// <summary>
    /// Resolves a mixed list of file uploads + URL references into RoomImage entities.
    /// Files are persisted to disk; URLs are used as-is.
    /// SortOrder is assigned by position; if no item is marked IsPrimary the first one is.
    /// </summary>
    Task<List<RoomImage>> ResolveRoomImagesAsync(
        int roomId,
        string roomName,
        List<IFormFile>? files,
        List<CreateRoomImageDTO>? urlImages,
        CancellationToken ct = default);
}

public sealed class FileUploadService : IFileUploadService
{
    private static readonly HashSet<string> AllowedExtensions =
        [".jpg", ".jpeg", ".png", ".webp"];

    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    private readonly IWebHostEnvironment _env;
    private readonly ILogger<FileUploadService> _logger;

    public FileUploadService(IWebHostEnvironment env, ILogger<FileUploadService> logger)
    {
        _env = env;
        _logger = logger;
    }

    public async Task<string> SaveImageAsync(IFormFile file, CancellationToken ct = default)
    {
        if (file is null || file.Length == 0)
            throw new InvalidOperationException("No file provided.");

        if (file.Length > MaxFileSizeBytes)
            throw new InvalidOperationException($"'{file.FileName}' exceeds the 5 MB limit.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            throw new InvalidOperationException(
                $"'{file.FileName}' has unsupported type '{ext}'. Allowed: {string.Join(", ", AllowedExtensions)}");

        var uploadsDir = Path.Combine(
            _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot"),
            "uploads");

        Directory.CreateDirectory(uploadsDir);

        var safeName = $"{Guid.NewGuid():N}{ext}";
        var filePath = Path.Combine(uploadsDir, safeName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream, ct);

        var url = $"/uploads/{safeName}";

        _logger.LogInformation(
            "Image saved: {OriginalName} -> {Url} ({Size} bytes)",
            file.FileName, url, file.Length);

        return url;
    }

    public async Task<List<RoomImage>> ResolveRoomImagesAsync(
        int roomId,
        string roomName,
        List<IFormFile>? files,
        List<CreateRoomImageDTO>? urlImages,
        CancellationToken ct = default)
    {
        var images = new List<RoomImage>();
        var sortOrder = 0;

        // ── File uploads first ────────────────────────────────────────────────
        if (files is { Count: > 0 })
        {
            foreach (var file in files)
            {
                var url = await SaveImageAsync(file, ct);
                images.Add(new RoomImage
                {
                    RoomId = roomId,
                    Url = url,
                    AltText = Path.GetFileNameWithoutExtension(file.FileName).Replace('-', ' ').Replace('_', ' '),
                    SortOrder = sortOrder++,
                    IsPrimary = false   // will be resolved below
                });
            }
        }

        // ── URL-based images ──────────────────────────────────────────────────
        if (urlImages is { Count: > 0 })
        {
            foreach (var img in urlImages)
            {
                if (string.IsNullOrWhiteSpace(img.Url)) continue;

                images.Add(new RoomImage
                {
                    RoomId = roomId,
                    Url = img.Url,
                    AltText = img.AltText ?? roomName,
                    SortOrder = sortOrder++,
                    IsPrimary = img.IsPrimary
                });
            }
        }

        // ── Ensure exactly one primary ────────────────────────────────────────
        if (images.Count > 0)
        {
            var primaries = images.Where(i => i.IsPrimary).ToList();

            if (primaries.Count == 0)
            {
                images[0].IsPrimary = true;
            }
            else if (primaries.Count > 1)
            {
                // Keep only the first one marked as primary
                foreach (var extra in primaries.Skip(1))
                    extra.IsPrimary = false;
            }
        }

        return images;
    }
}
