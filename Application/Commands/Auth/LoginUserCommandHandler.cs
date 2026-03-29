using System.Net;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Auth;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuthServices;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace HotelBooking.API.Application.Commands.Auth;

public class LoginUserCommandHandler
    : IRequestHandler<LoginUserCommand, CommandResult<LoginUserDTO>>,
      IMediatorHandler
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtService _jwtService;

    public LoginUserCommandHandler(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtService jwtService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
    }

    public async Task<CommandResult<LoginUserDTO>> Handle(
        LoginUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Login.Email);

        if (user is null || !user.IsActive)
        {
            return new CommandResult<LoginUserDTO>
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Errors = ["Invalid email or password."]
            };
        }

        // Block staff with inactive employment statuses
        static bool IsBlockedStatus(StaffEmploymentStatus? s) => s is
            StaffEmploymentStatus.Resigned or
            StaffEmploymentStatus.Terminated or
            StaffEmploymentStatus.EndOfContract or
            StaffEmploymentStatus.AWOL or
            StaffEmploymentStatus.Retired or
            StaffEmploymentStatus.Inactive;

        if (user.EmploymentStatus.HasValue && IsBlockedStatus(user.EmploymentStatus))
        {
            return new CommandResult<LoginUserDTO>
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Errors = ["Your account has been deactivated. Please contact your administrator."]
            };
        }

        var result = await _signInManager.CheckPasswordSignInAsync(
            user, request.Login.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            return new CommandResult<LoginUserDTO>
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Errors = ["Invalid email or password."]
            };
        }

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "Customer";
        var token = _jwtService.GenerateToken(user.Id, role);

        return new CommandResult<LoginUserDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Login successful.",
            Response = new LoginUserDTO
            {
                UserId = user.Id,
                Token = token,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                RoleType = role
            }
        };
    }
}
