using System.Net;
using HotelBooking.API.Domain.DatabaseContext;
using HotelBooking.API.Domain.Entities;
using HotelBooking.API.Domain.Enums;
using HotelBooking.API.Models.DTO.AdminUsers;
using HotelBooking.API.Services;
using HotelBooking.API.Services.AuditServices;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace HotelBooking.API.Application.Commands.AdminUsers;

public record UpdateStaffUserCommand(string UserId, UpdateStaffUserDTO Model)
    : IRequest<CommandResult<StaffUserDetailDTO>>;

public class UpdateStaffUserCommandHandler
    : IRequestHandler<UpdateStaffUserCommand, CommandResult<StaffUserDetailDTO>>,
      IMediatorHandler
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;
    private readonly ILogger<UpdateStaffUserCommandHandler> _logger;

    public UpdateStaffUserCommandHandler(
        UserManager<ApplicationUser> userManager,
        AppDbContext context,
        IAuditService audit,
        ILogger<UpdateStaffUserCommandHandler> logger)
    {
        _userManager = userManager;
        _context = context;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<StaffUserDetailDTO>> Handle(
        UpdateStaffUserCommand request,
        CancellationToken cancellationToken)
    {
        var model = request.Model;

        var user = await _userManager.FindByIdAsync(request.UserId);

        if (user is null)
        {
            return new CommandResult<StaffUserDetailDTO>
            {
                StatusCode = HttpStatusCode.NotFound,
                Errors = ["User not found."]
            };
        }

        if (!Enum.TryParse<UserRole>(model.Role, true, out var newRole)
            || newRole == UserRole.Customer)
        {
            return new CommandResult<StaffUserDetailDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["Invalid staff role specified."]
            };
        }

        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.MobileNumber = model.MobileNumber;

        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            return new CommandResult<StaffUserDetailDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = updateResult.Errors
                    .Select(e => e.Description)
                    .ToList()
            };
        }

        // Handle role change
        var currentRoles = await _userManager.GetRolesAsync(user);
        var currentRole = currentRoles.FirstOrDefault();

        if (currentRole != newRole.ToString())
        {
            if (currentRole is not null)
            {
                await _userManager.RemoveFromRoleAsync(user, currentRole);
            }
            await _userManager.AddToRoleAsync(user, newRole.ToString());
        }

        _logger.LogInformation(
            "Staff user updated: {UserId}, new role: {Role}",
            request.UserId, newRole);

        await _audit.LogAsync(
            AuditActionType.StaffUserUpdated,
            nameof(ApplicationUser),
            0,
            $"Staff user {user.Email} updated, role: {newRole}");

        return new CommandResult<StaffUserDetailDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Staff user updated successfully.",
            Response = new StaffUserDetailDTO
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                MobileNumber = user.MobileNumber,
                Role = newRole.ToString(),
                EmploymentStatus = user.EmploymentStatus?.ToString(),
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            }
        };
    }
}
