using System.Net;
using HotelBooking.API.Application;
using HotelBooking.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers;

[Route("api/uploads")]
public class UploadsController : ControllerBase
{
    private readonly IFileUploadService _uploadService;
    private readonly ILogger<UploadsController> _logger;

    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public UploadsController(
        IFileUploadService uploadService,
        ILogger<UploadsController> logger)
    {
        _uploadService = uploadService;
        _logger = logger;
    }

    [Authorize(Roles = "Admin,HotelManager,FrontDeskOfficer,Housekeeping,Maintenance,ITSupport")]
    [HttpPost("images")]
    [RequestSizeLimit(MaxFileSizeBytes)]
    public async Task<ActionResult<CommandResult<UploadResultDTO>>> UploadImage(
        IFormFile file, CancellationToken ct)
    {
        try
        {
            var url = await _uploadService.SaveImageAsync(file, ct);

            _logger.LogInformation("Image uploaded: {FileName} -> {Url}", file.FileName, url);

            return Ok(new CommandResult<UploadResultDTO>
            {
                StatusCode = HttpStatusCode.OK,
                Message = "Image uploaded successfully.",
                Response = new UploadResultDTO
                {
                    Url = url,
                    FileName = Path.GetFileName(url),
                    OriginalName = file.FileName,
                    Size = file.Length
                }
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new CommandResult<UploadResultDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = [ex.Message]
            });
        }
    }

    [Authorize(Roles = "Admin,HotelManager,FrontDeskOfficer,Housekeeping,Maintenance,ITSupport")]
    [HttpPost("images/batch")]
    [RequestSizeLimit(25 * 1024 * 1024)] // 25 MB total
    public async Task<ActionResult<CommandResult<List<UploadResultDTO>>>> UploadImages(
        List<IFormFile> files, CancellationToken ct)
    {
        if (files is null || files.Count == 0)
        {
            return BadRequest(new CommandResult<List<UploadResultDTO>>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["No files provided."]
            });
        }

        var results = new List<UploadResultDTO>();
        var errors = new List<string>();

        foreach (var file in files)
        {
            try
            {
                var url = await _uploadService.SaveImageAsync(file, ct);
                results.Add(new UploadResultDTO
                {
                    Url = url,
                    FileName = Path.GetFileName(url),
                    OriginalName = file.FileName,
                    Size = file.Length
                });
            }
            catch (InvalidOperationException ex)
            {
                errors.Add(ex.Message);
            }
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
