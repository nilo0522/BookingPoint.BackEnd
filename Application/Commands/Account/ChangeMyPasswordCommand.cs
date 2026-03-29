using System.Net;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Account;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using HotelBooking.API.Services.AuthServices;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace HotelBooking.API.Application.Commands.Account;

public record ChangeMyPasswordCommand(ChangePasswordDTO Model)
    : IRequest<CommandResult<bool>>;

public class ChangeMyPasswordCommandHandler
    : IRequestHandler<ChangeMyPasswordCommand, CommandResult<bool>>,
      IMediatorHandler
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICurrentUserService _currentUser;
    private readonly IAuditService _audit;
    private readonly ILogger<ChangeMyPasswordCommandHandler> _logger;

    public ChangeMyPasswordCommandHandler(
        UserManager<ApplicationUser> userManager,
        ICurrentUserService currentUser,
        IAuditService audit,
        ILogger<ChangeMyPasswordCommandHandler> logger)
    {
        _userManager = userManager;
        _currentUser = currentUser;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<bool>> Handle(
        ChangeMyPasswordCommand request,
        CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Errors = ["You must be logged in to change your password."]
            };
        }

        var user = await _userManager.FindByIdAsync(_currentUser.UserId);

        if (user is null)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["Account not found."]
            };
        }

        var result = await _userManager.ChangePasswordAsync(
            user,
            request.Model.CurrentPassword,
            request.Model.NewPassword);

        if (!result.Succeeded)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = result.Errors
                    .Select(e => e.Code == "PasswordMismatch"
                        ? "Your current password is incorrect."
                        : e.Description)
                    .ToList()
            };
        }

        _logger.LogInformation(
            "User {UserId} changed their password",
            _currentUser.UserId);

        await _audit.LogAsync(
            AuditActionType.PasswordChanged,
            nameof(ApplicationUser),
            0,
            $"User changed own password");

        return new CommandResult<bool>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Password changed successfully.",
            Response = true
        };
    }
}
