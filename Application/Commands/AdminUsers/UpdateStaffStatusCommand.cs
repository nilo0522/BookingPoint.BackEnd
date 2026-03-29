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

public record UpdateStaffStatusCommand(string UserId, UpdateStaffStatusDTO Model)
    : IRequest<CommandResult<StaffUserDetailDTO>>;

public class UpdateStaffStatusCommandHandler
    : IRequestHandler<UpdateStaffStatusCommand, CommandResult<StaffUserDetailDTO>>,
      IMediatorHandler
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;
    private readonly ILogger<UpdateStaffStatusCommandHandler> _logger;

    public UpdateStaffStatusCommandHandler(
        UserManager<ApplicationUser> userManager,
        AppDbContext context,
        IAuditService audit,
        ILogger<UpdateStaffStatusCommandHandler> logger)
    {
        _userManager = userManager;
        _context = context;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<StaffUserDetailDTO>> Handle(
        UpdateStaffStatusCommand request,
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

        if (!Enum.TryParse<StaffEmploymentStatus>(
                model.EmploymentStatus, true, out var status))
        {
            return new CommandResult<StaffUserDetailDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["Invalid employment status specified."]
            };
        }

        user.EmploymentStatus = status;
        user.IsActive = model.IsActive;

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

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? string.Empty;

        _logger.LogInformation(
            "Staff status updated: {UserId}, status: {Status}, active: {IsActive}",
            request.UserId, status, model.IsActive);

        await _audit.LogAsync(
            AuditActionType.StaffStatusUpdated,
            nameof(ApplicationUser),
            0,
            $"Staff user {user.Email} status: {status}, active: {model.IsActive}");

        return new CommandResult<StaffUserDetailDTO>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Staff status updated successfully.",
            Response = new StaffUserDetailDTO
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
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
