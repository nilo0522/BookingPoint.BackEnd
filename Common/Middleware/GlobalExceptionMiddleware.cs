using FluentValidation;
using HotelBooking.API.Common.Responses;

namespace HotelBooking.API.Common.Middleware;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            await HandleValidationException(context, ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            await HandleUnauthorizedException(context, ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unhandled exception: {Message}",
                ex.Message);

            await HandleGenericException(context);
        }
    }

    private static async Task HandleValidationException(
        HttpContext context,
        ValidationException ex)
    {
        var errors = ex.Errors
            .Select(e => e.ErrorMessage)
            .ToList();

        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/json";

        var response = ApiResponse<object>.Fail(
            "Validation failed.",
            StatusCodes.Status400BadRequest,
            errors);

        await context.Response.WriteAsJsonAsync(response);
    }

    private static async Task HandleUnauthorizedException(
        HttpContext context,
        UnauthorizedAccessException ex)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";

        var response = ApiResponse<object>.Unauthorized(
            ex.Message);

        await context.Response.WriteAsJsonAsync(response);
    }

    private static async Task HandleGenericException(
        HttpContext context)
    {
        context.Response.StatusCode =
            StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        var response = ApiResponse<object>.Fail(
            "An unexpected error occurred.",
            StatusCodes.Status500InternalServerError);

        await context.Response.WriteAsJsonAsync(response);
    }
}
