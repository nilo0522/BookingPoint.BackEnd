using FluentValidation;
using HotelBooking.API.Application.Commands.Website;

namespace HotelBooking.API.Application.Validators.Website;

public sealed class CreateFeaturedRoomValidator
    : AbstractValidator<CreateFeaturedRoomCommand>
{
    public CreateFeaturedRoomValidator()
    {
        RuleFor(x => x.FeaturedRoom.RoomId)
            .GreaterThan(0).WithMessage("Room ID is required.");

        RuleFor(x => x.FeaturedRoom.SortOrder)
            .GreaterThanOrEqualTo(0);
    }
}
