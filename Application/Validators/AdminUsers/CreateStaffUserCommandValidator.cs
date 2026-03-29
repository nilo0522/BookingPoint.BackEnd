using FluentValidation;
using HotelBooking.API.Application.Commands.AdminUsers;
using HotelBooking.API.Domain.Enums;

namespace HotelBooking.API.Application.Validators.AdminUsers;

public sealed class CreateStaffUserCommandValidator
    : AbstractValidator<CreateStaffUserCommand>
{
    private static readonly string[] ValidStaffRoles = Enum
        .GetValues<UserRole>()
        .Where(r => r != UserRole.Customer)
        .Select(r => r.ToString())
        .ToArray();

    public CreateStaffUserCommandValidator()
    {
        RuleFor(x => x.Model.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100).WithMessage("First name must not exceed 100 characters.");

        RuleFor(x => x.Model.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100).WithMessage("Last name must not exceed 100 characters.");

        RuleFor(x => x.Model.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.")
            .MaximumLength(256).WithMessage("Email must not exceed 256 characters.");

        RuleFor(x => x.Model.MobileNumber)
            .MaximumLength(20).WithMessage("Mobile number must not exceed 20 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Model.MobileNumber));

        RuleFor(x => x.Model.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters.")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one number.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character.");

        RuleFor(x => x.Model.ConfirmPassword)
            .NotEmpty().WithMessage("Please confirm the password.")
            .Equal(x => x.Model.Password).WithMessage("Passwords do not match.");

        RuleFor(x => x.Model.Role)
            .NotEmpty().WithMessage("Role is required.")
            .Must(r => ValidStaffRoles.Contains(r))
            .WithMessage($"Role must be one of: {string.Join(", ", ValidStaffRoles)}.");

        RuleFor(x => x.Model.EmploymentStatus)
            .Must(s => string.IsNullOrWhiteSpace(s)
                       || Enum.TryParse<StaffEmploymentStatus>(s, true, out _))
            .WithMessage("Invalid employment status.");
    }
}
