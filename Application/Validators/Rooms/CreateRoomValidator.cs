using FluentValidation;
using HotelBooking.API.Application.Commands.Rooms;

namespace HotelBooking.API.Application.Validators.Rooms;

public sealed class CreateRoomValidator
    : AbstractValidator<CreateRoomCommand>
{
    public CreateRoomValidator()
    {
        RuleFor(x => x.Room.Name)
            .NotEmpty().WithMessage("Room name is required.")
            .MaximumLength(200).WithMessage("Room name must not exceed 200 characters.");

        RuleFor(x => x.Room.PricePerNight)
            .GreaterThan(0).WithMessage("Price per night must be greater than zero.");

        RuleFor(x => x.Room.MaxGuests)
            .InclusiveBetween(1, 10).WithMessage("Max guests must be between 1 and 10.");

        RuleFor(x => x.Room.HotelId)
            .GreaterThan(0).WithMessage("Hotel is required.");

        RuleFor(x => x.Room.RoomTypeId)
            .GreaterThan(0).WithMessage("Room type is required.");
    }
}
