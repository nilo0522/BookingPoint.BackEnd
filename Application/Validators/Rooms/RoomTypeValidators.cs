using FluentValidation;
using HotelBooking.API.Application.Commands.Rooms;

namespace HotelBooking.API.Application.Validators.Rooms;

public sealed class CreateRoomTypeValidator
    : AbstractValidator<CreateRoomTypeCommand>
{
    public CreateRoomTypeValidator()
    {
        RuleFor(x => x.RoomType.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100);

        RuleFor(x => x.RoomType.Description)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.RoomType.Description));
    }
}

public sealed class UpdateRoomTypeValidator
    : AbstractValidator<UpdateRoomTypeCommand>
{
    public UpdateRoomTypeValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid room type ID.");

        RuleFor(x => x.RoomType.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100);

        RuleFor(x => x.RoomType.Description)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.RoomType.Description));
    }
}
