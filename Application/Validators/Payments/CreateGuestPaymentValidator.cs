using FluentValidation;
using HotelBooking.API.Application.Commands.Payments;

namespace HotelBooking.API.Application.Validators.Payments;

public sealed class CreateGuestPaymentValidator
    : AbstractValidator<CreateGuestPaymentCommand>
{
    public CreateGuestPaymentValidator()
    {
        RuleFor(x => x.BookingId)
            .GreaterThan(0).WithMessage("Booking ID is required.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email is required.");

        RuleFor(x => x.PaymentMethod)
            .NotEmpty().WithMessage("Payment method is required.");
    }
}
