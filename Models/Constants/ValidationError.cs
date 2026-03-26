using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.API.Services.Constant
{
    public class ErrorObjectResult : ObjectResult
    {
        public ErrorObjectResult(object o) : base(o)
        {
        }
    }

    public class Error
    {
        public int StatusCode = 400;
        public string Title = "Bad Request";
        public string Message = "Something is wrong with the request";
        public object Payload = null;
        public string Tag = null;
        public string Type = "Error";
    }

    public class ValidationError : Error
    {
        public ValidationError(int statusCode = 400)
        {
            StatusCode = statusCode;
            Title = "Validation Failed";
            Message = "The form contains invalid fields";
        }
    }
}
