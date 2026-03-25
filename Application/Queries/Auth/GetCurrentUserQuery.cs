using System.Net;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Models.DTO.Auth;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuthServices;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace HotelBooking.API.Application.Queries.Auth;

public record GetCurrentUserQuery : IRequest<CommandResult<LoginUserDTO>>;

public class GetCurrentUserQueryHandler
    : IRequestHandler<GetCurrentUserQuery, CommandResult<LoginUserDTO>>,
      IMediatorHandler
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICurrentUserService _currentUser;

    public GetCurrentUserQueryHandler(
        UserManager<ApplicationUser> userManager,
        ICurrentUserService currentUser)
    {
        _userManager = userManager;
        _currentUser = currentUser;
    }

    public async Task<CommandResult<LoginUserDTO>> Handle(
        GetCurrentUserQuery request,
        CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated ||
            string.IsNullOrEmpty(_currentUser.UserId))
        {
            return new CommandResult<LoginUserDTO>
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Errors = ["Not authenticated."]
            };
        }

        var user = await _userManager.FindByIdAsync(_currentUser.UserId);

        if (user is null || !user.IsActive)
        {
            return new CommandResult<LoginUserDTO>
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Errors = ["User not found or inactive."]
            };
        }

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "Customer";

        return new CommandResult<LoginUserDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Response = new LoginUserDTO
            {
                UserId = user.Id,
                Token = string.Empty, // No new token on /me
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                RoleType = role
            }
        };
    }
}
