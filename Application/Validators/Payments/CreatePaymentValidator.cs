using FluentValidation;
using HotelBooking.API.Application.Commands.Payments;
using HotelBooking.API.Services.Constant.UserPayments;

namespace HotelBooking.API.Application.Validators.Payments;

public sealed class CreatePaymentValidator
    : AbstractValidator<CreatePaymentCommand>
{
    private static readonly string[] ValidMethods =
        Enum.GetNames<PaymentMethodType>();

    public CreatePaymentValidator()
    {
        RuleFor(x => x.Dto.BookingId)
            .GreaterThan(0).WithMessage("Booking ID is required.");

        RuleFor(x => x.Dto.PaymentMethod)
            .NotEmpty().WithMessage("Payment method is required.")
            .Must(m => ValidMethods.Contains(m, StringComparer.OrdinalIgnoreCase))
            .WithMessage($"Invalid payment method. Valid values: {string.Join(", ", ValidMethods)}.");
    }
}
