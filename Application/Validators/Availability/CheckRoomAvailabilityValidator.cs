using FluentValidation;
using HotelBooking.API.Application.Queries.Availability;

namespace HotelBooking.API.Application.Validators.Availability;

public sealed class CheckRoomAvailabilityValidator
    : AbstractValidator<CheckRoomAvailabilityQuery>
{
    public CheckRoomAvailabilityValidator()
    {
        RuleFor(x => x.RoomId)
            .GreaterThan(0).WithMessage("Room ID is required.");

        RuleFor(x => x.CheckInDate)
            .NotEmpty().WithMessage("Check-in date is required.");

        RuleFor(x => x.CheckOutDate)
            .NotEmpty().WithMessage("Check-out date is required.")
            .GreaterThan(x => x.CheckInDate)
            .WithMessage("Check-out date must be after check-in date.");
    }
}
