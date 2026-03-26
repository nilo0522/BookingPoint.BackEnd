using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.API.Services.Validations.Props
{
    public class Result
    {
        public string Name { get; set; }
        public string[] Errors { get; set; }
    }
}
