using FluentValidation;
using HotelBooking.API.Models.DTO.Refunds;

namespace HotelBooking.API.Application.Validators.Refunds;

public class CreateRefundRequestValidator : AbstractValidator<CreateRefundRequestDTO>
{
    public CreateRefundRequestValidator()
    {
        RuleFor(x => x.BookingId)
            .GreaterThan(0)
            .WithMessage("Booking ID is required.");

        RuleFor(x => x.Reason)
            .MaximumLength(500)
            .WithMessage("Reason must not exceed 500 characters.");
    }
}
