using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.API.Services.DTO.Customer
{
    public class CreateUserLoginCustomerDTO : CreateCustomerResultDTO
    {
        public DateTimeOffset? Expiration { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { set; get; }
        public string? RoleType { set; get; }
    }
}
