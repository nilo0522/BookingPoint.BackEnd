using System.Net;
using HotelBooking.API.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Route("api/uploads")]
public class UploadsController : ControllerBase
{
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<UploadsController> _logger;

    private static readonly HashSet<string> AllowedExtensions =
        [".jpg", ".jpeg", ".png", ".webp"];

    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public UploadsController(
        IWebHostEnvironment env,
        ILogger<UploadsController> logger)
    {
        _env = env;
        _logger = logger;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("images")]
    [RequestSizeLimit(MaxFileSizeBytes)]
    public async Task<ActionResult<CommandResult<UploadResultDTO>>> UploadImage(
        IFormFile file)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new CommandResult<UploadResultDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["No file provided."]
            });
        }

        if (file.Length > MaxFileSizeBytes)
        {
            return BadRequest(new CommandResult<UploadResultDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["File exceeds maximum size of 5 MB."]
            });
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
        {
            return BadRequest(new CommandResult<UploadResultDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = [$"File type '{extension}' is not allowed. Allowed: {string.Join(", ", AllowedExtensions)}"]
            });
        }

        var uploadsDir = Path.Combine(_env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot"), "uploads");
        Directory.CreateDirectory(uploadsDir);

        var safeName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploadsDir, safeName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        var url = $"/uploads/{safeName}";

        _logger.LogInformation(
            "Image uploaded: {FileName} -> {Url} ({Size} bytes)",
            file.FileName, url, file.Length);

        return Ok(new CommandResult<UploadResultDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Image uploaded successfully.",
            Response = new UploadResultDTO
            {
                Url = url,
                FileName = safeName,
                OriginalName = file.FileName,
                Size = file.Length
            }
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("images/batch")]
    [RequestSizeLimit(25 * 1024 * 1024)] // 25 MB total
    public async Task<ActionResult<CommandResult<List<UploadResultDTO>>>> UploadImages(
        List<IFormFile> files)
    {
        if (files is null || files.Count == 0)
        {
            return BadRequest(new CommandResult<List<UploadResultDTO>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["No files provided."]
            });
        }

        var uploadsDir = Path.Combine(_env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot"), "uploads");
        Directory.CreateDirectory(uploadsDir);

        var results = new List<UploadResultDTO>();
        var errors = new List<string>();

        foreach (var file in files)
        {
            if (file.Length > MaxFileSizeBytes)
            {
                errors.Add($"'{file.FileName}' exceeds 5 MB limit.");
                continue;
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                errors.Add($"'{file.FileName}' has unsupported type '{extension}'.");
                continue;
            }

            var safeName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadsDir, safeName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            results.Add(new UploadResultDTO
            {
                Url = $"/uploads/{safeName}",
                FileName = safeName,
                OriginalName = file.FileName,
                Size = file.Length
            });
        }

        if (results.Count == 0)
        {
            return BadRequest(new CommandResult<List<UploadResultDTO>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = errors
            });
        }

        _logger.LogInformation("Batch upload: {Count} images uploaded", results.Count);

        return Ok(new CommandResult<List<UploadResultDTO>>
        {
            StatusCode = HttpStatusCode.OK,
            Message = $"{results.Count} image(s) uploaded successfully.",
            Response = results,
            Errors = errors.Count > 0 ? errors : null
        });
    }
}

public sealed class UploadResultDTO
{
    public string Url { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string OriginalName { get; set; } = string.Empty;
    public long Size { get; set; }
}
