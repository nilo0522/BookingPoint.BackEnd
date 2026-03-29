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

public record CreateStaffUserCommand(CreateStaffUserDTO Model)
    : IRequest<CommandResult<StaffUserDTO>>;

public class CreateStaffUserCommandHandler
    : IRequestHandler<CreateStaffUserCommand, CommandResult<StaffUserDTO>>,
      IMediatorHandler
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _context;
    private readonly IAuditService _audit;
    private readonly ILogger<CreateStaffUserCommandHandler> _logger;

    public CreateStaffUserCommandHandler(
        UserManager<ApplicationUser> userManager,
        AppDbContext context,
        IAuditService audit,
        ILogger<CreateStaffUserCommandHandler> logger)
    {
        _userManager = userManager;
        _context = context;
        _audit = audit;
        _logger = logger;
    }

    public async Task<CommandResult<StaffUserDTO>> Handle(
        CreateStaffUserCommand request,
        CancellationToken cancellationToken)
    {
        var model = request.Model;

        if (!Enum.TryParse<UserRole>(model.Role, true, out var role)
            || role == UserRole.Customer)
        {
            return new CommandResult<StaffUserDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["Invalid staff role specified."]
            };
        }

        var existing = await _userManager.FindByEmailAsync(model.Email);

        if (existing is not null)
        {
            return new CommandResult<StaffUserDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = ["An account with this email already exists."]
            };
        }

        StaffEmploymentStatus? employmentStatus = null;
        if (!string.IsNullOrWhiteSpace(model.EmploymentStatus))
        {
            if (!Enum.TryParse<StaffEmploymentStatus>(
                    model.EmploymentStatus, true, out var parsed))
            {
                return new CommandResult<StaffUserDTO>
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Errors = ["Invalid employment status specified."]
                };
            }
            employmentStatus = parsed;
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            MobileNumber = model.MobileNumber,
            EmailConfirmed = true,
            EmploymentStatus = employmentStatus ?? StaffEmploymentStatus.Active,
            IsActive = true
        };

        var createResult = await _userManager.CreateAsync(user, model.Password);

        if (!createResult.Succeeded)
        {
            return new CommandResult<StaffUserDTO>
            {
                StatusCode = HttpStatusCode.BadRequest,
                Errors = createResult.Errors
                    .Select(e => e.Description)
                    .ToList()
            };
        }

        await _userManager.AddToRoleAsync(user, role.ToString());

        _logger.LogInformation(
            "Staff user created: {Email} with role {Role}",
            user.Email, role);

        await _audit.LogAsync(
            AuditActionType.StaffUserCreated,
            nameof(ApplicationUser),
            0,
            $"Staff user {user.Email} created with role {role}");

        return new CommandResult<StaffUserDTO>
        {
            StatusCode = HttpStatusCode.Created,
            Message = "Staff user created successfully.",
            Response = new StaffUserDTO
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                MobileNumber = user.MobileNumber,
                Role = role.ToString(),
                EmploymentStatus = user.EmploymentStatus?.ToString(),
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            }
        };
    }
}
