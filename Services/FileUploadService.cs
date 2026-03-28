using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Models.DTO.Rooms;
using HotelBooking.API.Models.Settings;
using Microsoft.Extensions.Options;

namespace HotelBooking.API.Services;

public interface IFileUploadService
{
    /// <summary>
    /// Uploads an image to Azure Blob Storage and returns the public CDN URL.
    /// Throws InvalidOperationException if the file is invalid.
    /// </summary>
    Task<string> SaveImageAsync(IFormFile file, CancellationToken ct = default);

    /// <summary>
    /// Resolves a mixed list of file uploads + URL references into RoomImage entities.
    /// Files are uploaded to Azure Blob; URLs are used as-is.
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

    private static readonly Dictionary<string, string> ContentTypes = new()
    {
        [".jpg"]  = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"]  = "image/png",
        [".webp"] = "image/webp",
    };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    private readonly BlobContainerClient _container;
    private readonly ILogger<FileUploadService> _logger;

    public FileUploadService(
        IOptions<BlobStorageSettings> settings,
        ILogger<FileUploadService> logger)
    {
        _logger = logger;

        var cfg = settings.Value;
        var serviceClient = new BlobServiceClient(cfg.DefaultConnection);
        _container = serviceClient.GetBlobContainerClient(cfg.Container);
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

        // Ensure container exists and is publicly readable
        await _container.CreateIfNotExistsAsync(PublicAccessType.Blob, cancellationToken: ct);

        var blobName = $"rooms/{Guid.NewGuid():N}{ext}";
        var blobClient = _container.GetBlobClient(blobName);

        var headers = new BlobHttpHeaders
        {
            ContentType = ContentTypes.GetValueOrDefault(ext, "application/octet-stream")
        };

        await using var stream = file.OpenReadStream();
        await blobClient.UploadAsync(stream, new BlobUploadOptions { HttpHeaders = headers }, ct);

        var url = blobClient.Uri.ToString();

        _logger.LogInformation(
            "Image uploaded to Azure Blob: {OriginalName} -> {Url} ({Size} bytes)",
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
