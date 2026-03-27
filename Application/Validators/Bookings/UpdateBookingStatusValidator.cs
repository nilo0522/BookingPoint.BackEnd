using FluentValidation;
using HotelBooking.API.Application.Commands.Bookings;
using HotelBooking.API.Domain.Enums;

namespace HotelBooking.API.Application.Validators.Bookings;

public sealed class UpdateBookingStatusValidator
    : AbstractValidator<UpdateBookingStatusCommand>
{
    private static readonly string[] ValidStatuses =
        Enum.GetNames<BookingStatus>();

    public UpdateBookingStatusValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Booking ID is required.");

        RuleFor(x => x.Status.Status)
            .NotEmpty().WithMessage("Status is required.")
            .Must(s => ValidStatuses.Contains(s, StringComparer.OrdinalIgnoreCase))
            .WithMessage(
                $"Invalid status. Valid values: {string.Join(", ", ValidStatuses)}.");
    }
}
