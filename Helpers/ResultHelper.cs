using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace HotelBooking.API.Helpers;

public static class ResultHelper
{
    public static ActionResult ToObjectResult(
        dynamic obj, HttpStatusCode statusCode)
    {
        return new ObjectResult(obj)
        {
            StatusCode = (int)statusCode,
            ContentTypes = { "application/json" }
        };
    }
}
