using FluentValidation;
using HotelBooking.API.Application.Commands.Bookings;
using HotelBooking.API.Services.AuthServices;

namespace HotelBooking.API.Application.Validators.Bookings;

public sealed class CreateBookingValidator
    : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingValidator(ICurrentUserService currentUser)
    {
        RuleFor(x => x.Booking.RoomTypeId)
            .GreaterThan(0).WithMessage("Room type is required.");

        RuleFor(x => x.Booking.CheckInDate)
            .NotEmpty().WithMessage("Check-in date is required.")
            .Must(d =>
            {
                var pht = TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila");
                var today = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, pht).Date;
                var checkIn = TimeZoneInfo.ConvertTimeFromUtc(d.UtcDateTime, pht).Date;
                return checkIn >= today;
            })
            .WithMessage("Check-in date cannot be in the past.");

        RuleFor(x => x.Booking.CheckOutDate)
            .NotEmpty().WithMessage("Check-out date is required.")
            .GreaterThan(x => x.Booking.CheckInDate)
            .WithMessage("Check-out date must be after check-in date.");

        RuleFor(x => x.Booking.GuestCount)
            .InclusiveBetween(1, 10)
            .WithMessage("Guest count must be between 1 and 10.");

        // Guest fields required when not authenticated
        When(_ => !currentUser.IsAuthenticated, () =>
        {
            RuleFor(x => x.Booking.GuestFirstName)
                .NotEmpty().WithMessage("First name is required.")
                .MaximumLength(100);

            RuleFor(x => x.Booking.GuestLastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MaximumLength(100);

            RuleFor(x => x.Booking.GuestEmail)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email is required.")
                .MaximumLength(200);

            RuleFor(x => x.Booking.GuestPhone)
                .NotEmpty().WithMessage("Phone number is required.")
                .MaximumLength(50);
        });

        // Optional field constraints (apply always)
        RuleFor(x => x.Booking.GuestSalutation)
            .MaximumLength(20)
            .When(x => !string.IsNullOrEmpty(x.Booking.GuestSalutation));

        RuleFor(x => x.Booking.GuestNationality)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.Booking.GuestNationality));

        RuleFor(x => x.Booking.GuestAddress)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.Booking.GuestAddress));

        // Account creation validation
        When(x => x.Booking.CreateAccount, () =>
        {
            RuleFor(x => x.Booking.Password)
                .NotEmpty().WithMessage("Password is required when creating an account.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters.");

            RuleFor(x => x.Booking.GuestEmail)
                .NotEmpty().WithMessage("Email is required to create an account.")
                .EmailAddress().WithMessage("A valid email is required.");
        });
    }
}
