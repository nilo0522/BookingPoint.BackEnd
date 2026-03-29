using System.Net;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.Account;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace HotelBooking.API.Application.Commands.Account;

public record AdminResetUserPasswordCommand(string UserId, AdminResetPasswordDTO Model)
    : IRequest<CommandResult<bool>>;

public class AdminResetUserPasswordCommandHandler
    : IRequestHandler<AdminResetUserPasswordCommand, CommandResult<bool>>,
      IMediatorHandler
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuditService _audit;
    private readonly ILogger<AdminResetUserPasswordCommandHandler> _logger;

    public AdminResetUserPasswordCommandHandler(
        UserManager<ApplicationUser> userManager,
        IAuditService audit,
        ILogger<AdminResetUserPasswordCommandHandler> logger)
    {
        _userManager = userManager;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<bool>> Handle(
        AdminResetUserPasswordCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);

        if (user is null)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["User not found."]
            };
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(
            user, token, request.Model.NewPassword);

        if (!result.Succeeded)
        {
            return new CommandResult<bool>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = result.Errors
                    .Select(e => e.Description)
                    .ToList()
            };
        }

        _logger.LogInformation(
            "Admin reset password for user {UserId}",
            request.UserId);

        await _audit.LogAsync(
            AuditActionType.PasswordResetByAdmin,
            nameof(ApplicationUser),
            0,
            $"Admin reset password for user {user.Email}");

        return new CommandResult<bool>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Password has been reset successfully.",
            Response = true
        };
    }
}
