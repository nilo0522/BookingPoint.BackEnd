using FluentValidation;
using HotelBooking.API.Application.Commands.Auth;

namespace HotelBooking.API.Application.Validators.Auth;

public sealed class LoginUserCommandValidator
    : AbstractValidator<LoginUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(x => x.Login.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.");

        RuleFor(x => x.Login.Password)
            .NotEmpty().WithMessage("Password is required.");
    }
}
