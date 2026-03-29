using FluentValidation;
using HotelBooking.API.Application.Commands.Website;

namespace HotelBooking.API.Application.Validators.Website;

public sealed class CreateServiceItemValidator
    : AbstractValidator<CreateServiceItemCommand>
{
    public CreateServiceItemValidator()
    {
        RuleFor(x => x.Service.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200);

        RuleFor(x => x.Service.Description)
            .MaximumLength(1000);

        RuleFor(x => x.Service.IconName)
            .MaximumLength(100);

        RuleFor(x => x.Service.ImageUrl)
            .MaximumLength(500);

        RuleFor(x => x.Service.SortOrder)
            .GreaterThanOrEqualTo(0);
    }
}

public sealed class UpdateServiceItemValidator
    : AbstractValidator<UpdateServiceItemCommand>
{
    public UpdateServiceItemValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Service.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200);

        RuleFor(x => x.Service.Description)
            .MaximumLength(1000);

        RuleFor(x => x.Service.IconName)
            .MaximumLength(100);

        RuleFor(x => x.Service.ImageUrl)
            .MaximumLength(500);

        RuleFor(x => x.Service.SortOrder)
            .GreaterThanOrEqualTo(0);
    }
}
