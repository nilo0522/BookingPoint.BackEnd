using FluentValidation;
using HotelBooking.API.Application.Commands.AdminUsers;
using HotelBooking.API.Domain.Enums;

namespace HotelBooking.API.Application.Validators.AdminUsers;

public sealed class UpdateStaffUserCommandValidator
    : AbstractValidator<UpdateStaffUserCommand>
{
    private static readonly string[] ValidStaffRoles = Enum
        .GetValues<UserRole>()
        .Where(r => r != UserRole.Customer)
        .Select(r => r.ToString())
        .ToArray();

    public UpdateStaffUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");

        RuleFor(x => x.Model.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100).WithMessage("First name must not exceed 100 characters.");

        RuleFor(x => x.Model.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100).WithMessage("Last name must not exceed 100 characters.");

        RuleFor(x => x.Model.MobileNumber)
            .MaximumLength(20).WithMessage("Mobile number must not exceed 20 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Model.MobileNumber));

        RuleFor(x => x.Model.Role)
            .NotEmpty().WithMessage("Role is required.")
            .Must(r => ValidStaffRoles.Contains(r))
            .WithMessage($"Role must be one of: {string.Join(", ", ValidStaffRoles)}.");
    }
}
