using Microsoft.AspNetCore.Identity;
using HotelBooking.API.Domain.Interfaces;

namespace HotelBooking.API.Domain.Entities;

public sealed class ApplicationUser : IdentityUser, IAuditableEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? MobileNumber { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsActive { get; set; } = true;
}
