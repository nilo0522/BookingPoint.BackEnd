using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.API.Services.DTO.User
{
    /// <summary>
    /// Add fields according to forms
    /// </summary>
    public class CreateUserDTO
    {
        public string UserName { set; get; }
        public string? Password { set; get; }
        public string FullName { set; get; }
        public string FirstName { set; get; }
        public string MiddleName { set; get; }
        public string LastName { set; get; }
        public string Email { set; get; }
        public DateTimeOffset DateOfBirth { set; get; }
        public string? PhotoUrl { get; set; }
        public string? Nationality { set; get; }
        public string? CivilStatus { set; get; }
        public string? Suffix { get; set; }
        public string? Gender { get; set; }
        public string? Religion { set; get; }
        public string? Occupation { set; get; }
        public string Address { set; get; }
        public string PhoneNumber { set; get; }
        public DateTimeOffset DateCreated { set; get; }
        public string? CreatedById { get; set; }
        public string? CreatedBy { get; set; }
        public string? LastModifiedById { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTimeOffset? LastModifiedDate { get; set; }
        public string UserType { get; set; }
        public string UserTypeWithId { get; set; }
        public string Coordinates { get; set; }
    }

    public class CreateUserResultDTO : CreateUserDTO
    {
        public string Id { set; get; }
    }
}
