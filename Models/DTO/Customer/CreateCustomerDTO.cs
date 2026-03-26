using HotelBooking.API.Services.DTO.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 

namespace HotelBooking.API.Services.DTO.Customer
{
    public class CreateCustomerDTO : CreateUserResultDTO
    {
        public bool IsBanned { get; set; }
        public string UserId { get; set; } = string.Empty;
    }

    public class CreateCustomerResultDTO : CreateCustomerDTO
    {
        public int CustomerId { set; get; }
    }
}
