using FluentValidation;
using HotelBooking.API.Application.Commands.Bookings;

namespace HotelBooking.API.Application.Validators.Bookings;

public sealed class CancelMyBookingValidator
    : AbstractValidator<CancelMyBookingCommand>
{
    public CancelMyBookingValidator()
    {
        RuleFor(x => x.BookingId)
            .GreaterThan(0).WithMessage("A valid booking is required.");
    }
}
