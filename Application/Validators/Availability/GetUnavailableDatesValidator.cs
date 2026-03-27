using FluentValidation;
using HotelBooking.API.Application.Queries.Availability;

namespace HotelBooking.API.Application.Validators.Availability;

public sealed class GetUnavailableDatesValidator
    : AbstractValidator<GetUnavailableDatesQuery>
{
    public GetUnavailableDatesValidator()
    {
        RuleFor(x => x.RoomId)
            .GreaterThan(0).WithMessage("Room ID is required.");

        RuleFor(x => x.From)
            .NotEmpty().WithMessage("From date is required.");

        RuleFor(x => x.To)
            .NotEmpty().WithMessage("To date is required.")
            .GreaterThan(x => x.From)
            .WithMessage("To date must be after From date.");
    }
}
