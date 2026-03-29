using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Models.DTO.AdminUsers;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace HotelBooking.API.Application.Queries.AdminUsers;

public record GetStaffUserByIdQuery(string UserId)
    : IRequest<CommandResult<StaffUserDetailDTO>>;

public class GetStaffUserByIdQueryHandler
    : IRequestHandler<GetStaffUserByIdQuery, CommandResult<StaffUserDetailDTO>>,
      IMediatorHandler
{
    private readonly UserManager<ApplicationUser> _userManager;

    public GetStaffUserByIdQueryHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<CommandResult<StaffUserDetailDTO>> Handle(
        GetStaffUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);

        if (user is null)
        {
            return new CommandResult<StaffUserDetailDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["User not found."]
            };
        }

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? string.Empty;

        return new CommandResult<StaffUserDetailDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Response = new StaffUserDetailDTO
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                MobileNumber = user.MobileNumber,
                Role = role,
                EmploymentStatus = user.EmploymentStatus?.ToString(),
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            }
        };
    }
}
