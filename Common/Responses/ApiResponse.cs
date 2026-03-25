using System.Net;

namespace HotelBooking.API.Common.Responses;

public sealed record ApiResponse<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public string? Message { get; init; }
    public List<string>? Errors { get; init; }
    public int StatusCode { get; init; }

    public static ApiResponse<T> Ok(T data, string? message = null) =>
        new()
        {
            Success = true,
            Data = data,
            Message = message,
            StatusCode = (int)HttpStatusCode.OK
        };

    public static ApiResponse<T> Created(T data, string? message = null) =>
        new()
        {
            Success = true,
            Data = data,
            Message = message,
            StatusCode = (int)HttpStatusCode.Created
        };

    public static ApiResponse<T> Fail(
        string message,
        int statusCode = (int)HttpStatusCode.BadRequest,
        List<string>? errors = null) =>
        new()
        {
            Success = false,
            Message = message,
            Errors = errors,
            StatusCode = statusCode
        };

    public static ApiResponse<T> NotFound(string message = "Resource not found.") =>
        new()
        {
            Success = false,
            Message = message,
            StatusCode = (int)HttpStatusCode.NotFound
        };

    public static ApiResponse<T> Unauthorized(string message = "Unauthorized.") =>
        new()
        {
            Success = false,
            Message = message,
            StatusCode = (int)HttpStatusCode.Unauthorized
        };
}
