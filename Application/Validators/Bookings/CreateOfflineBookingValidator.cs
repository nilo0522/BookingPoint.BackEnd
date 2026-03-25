using FluentValidation;
using HotelBooking.API.Application.Commands.Bookings;

namespace HotelBooking.API.Application.Validators.Bookings;

public sealed class CreateOfflineBookingValidator
    : AbstractValidator<CreateOfflineBookingCommand>
{
    public CreateOfflineBookingValidator()
    {
        RuleFor(x => x.Booking.RoomId)
            .GreaterThan(0).WithMessage("Room is required.");

        RuleFor(x => x.Booking.GuestName)
            .NotEmpty().WithMessage("Guest name is required.")
            .MaximumLength(200).WithMessage("Guest name must not exceed 200 characters.");

        RuleFor(x => x.Booking.GuestCount)
            .InclusiveBetween(1, 10).WithMessage("Guest count must be between 1 and 10.");

        RuleFor(x => x.Booking.CheckInDate)
            .NotEmpty().WithMessage("Check-in date is required.");

        RuleFor(x => x.Booking.CheckOutDate)
            .NotEmpty().WithMessage("Check-out date is required.")
            .GreaterThan(x => x.Booking.CheckInDate)
            .WithMessage("Check-out date must be after check-in date.");

        RuleFor(x => x.Booking.GuestEmail)
            .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Booking.GuestEmail))
            .WithMessage("Invalid email address.");
    }
}
