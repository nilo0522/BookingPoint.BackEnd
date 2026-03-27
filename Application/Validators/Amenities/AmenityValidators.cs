using FluentValidation;
using HotelBooking.API.Application.Commands.Amenities;

namespace HotelBooking.API.Application.Validators.Amenities;

public sealed class CreateAmenityValidator
    : AbstractValidator<CreateAmenityCommand>
{
    public CreateAmenityValidator()
    {
        RuleFor(x => x.Amenity.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100);

        RuleFor(x => x.Amenity.Icon)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.Amenity.Icon));
    }
}

public sealed class UpdateAmenityValidator
    : AbstractValidator<UpdateAmenityCommand>
{
    public UpdateAmenityValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid amenity ID.");

        RuleFor(x => x.Amenity.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100);

        RuleFor(x => x.Amenity.Icon)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.Amenity.Icon));
    }
}
