using FluentValidation;
using HotelBooking.API.Application.Commands.Bookings;

namespace HotelBooking.API.Application.Validators.Bookings;

public sealed class CreateBookingValidator
    : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingValidator()
    {
        RuleFor(x => x.Booking.RoomId)
            .GreaterThan(0).WithMessage("Room is required.");

        RuleFor(x => x.Booking.CheckInDate)
            .NotEmpty().WithMessage("Check-in date is required.")
            .Must(d => d.Date >= DateTimeOffset.UtcNow.Date)
            .WithMessage("Check-in date cannot be in the past.");

        RuleFor(x => x.Booking.CheckOutDate)
            .NotEmpty().WithMessage("Check-out date is required.")
            .GreaterThan(x => x.Booking.CheckInDate)
            .WithMessage("Check-out date must be after check-in date.");

        RuleFor(x => x.Booking.GuestCount)
            .InclusiveBetween(1, 10)
            .WithMessage("Guest count must be between 1 and 10.");
    }
}
