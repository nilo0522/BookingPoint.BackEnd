using FluentValidation;
using HotelBooking.API.Application.Commands.AdminUsers;
using HotelBooking.API.Domain.Enums;

namespace HotelBooking.API.Application.Validators.AdminUsers;

public sealed class UpdateStaffStatusCommandValidator
    : AbstractValidator<UpdateStaffStatusCommand>
{
    public UpdateStaffStatusCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");

        RuleFor(x => x.Model.EmploymentStatus)
            .NotEmpty().WithMessage("Employment status is required.")
            .Must(s => Enum.TryParse<StaffEmploymentStatus>(s, true, out _))
            .WithMessage("Invalid employment status.");
    }
}
