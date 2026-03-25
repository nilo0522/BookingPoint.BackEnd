using System.Net;

namespace HotelBooking.API.Application;

public class CommandResult<T>
{
    public bool IsSuccess => Errors == null || Errors.Count == 0;
    public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;
    public T? Response { get; set; }
    public List<string>? Errors { get; set; }
    public string? Message { get; set; }
}
