using System.Net;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Auth;
using HotelBooking.API.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace HotelBooking.API.Application.Commands.Auth;

public record RegisterUserCommand(RegisterUserDTO Register)
    : IRequest<CommandResult<RegisterUserResponseDTO>>;

public class RegisterUserCommandHandler
    : IRequestHandler<RegisterUserCommand, CommandResult<RegisterUserResponseDTO>>,
      IMediatorHandler
{
    private readonly UserManager<ApplicationUser> _userManager;

    public RegisterUserCommandHandler(
        UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<CommandResult<RegisterUserResponseDTO>> Handle(
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        var existing = await _userManager
            .FindByEmailAsync(request.Register.Email);

        if (existing is not null)
        {
            return new CommandResult<RegisterUserResponseDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["An account with this email already exists."]
            };
        }

        var user = new ApplicationUser
        {
            UserName = request.Register.Email,
            Email = request.Register.Email,
            FirstName = request.Register.FirstName,
            LastName = request.Register.LastName,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(
            user, request.Register.Password);

        if (!result.Succeeded)
        {
            return new CommandResult<RegisterUserResponseDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = result.Errors
                    .Select(e => e.Description)
                    .ToList()
            };
        }

        await _userManager.AddToRoleAsync(
            user, UserRole.Customer.ToString());

        return new CommandResult<RegisterUserResponseDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Message = "Registration successful.",
            Response = new RegisterUserResponseDTO
            {
                UserId = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName
            }
        };
    }
}
