using FluentValidation;
using HotelBooking.API.Application.Commands.Website;

namespace HotelBooking.API.Application.Validators.Website;

public sealed class CreateHeroSlideValidator
    : AbstractValidator<CreateHeroSlideCommand>
{
    public CreateHeroSlideValidator()
    {
        RuleFor(x => x.Slide.ImageUrl)
            .NotEmpty().WithMessage("Image URL is required.")
            .MaximumLength(500);

        RuleFor(x => x.Slide.Title)
            .MaximumLength(200);

        RuleFor(x => x.Slide.Subtitle)
            .MaximumLength(500);

        RuleFor(x => x.Slide.CtaText)
            .MaximumLength(100);

        RuleFor(x => x.Slide.CtaLink)
            .MaximumLength(500);

        RuleFor(x => x.Slide.SortOrder)
            .GreaterThanOrEqualTo(0);
    }
}

public sealed class UpdateHeroSlideValidator
    : AbstractValidator<UpdateHeroSlideCommand>
{
    public UpdateHeroSlideValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Slide.ImageUrl)
            .NotEmpty().WithMessage("Image URL is required.")
            .MaximumLength(500);

        RuleFor(x => x.Slide.Title)
            .MaximumLength(200);

        RuleFor(x => x.Slide.Subtitle)
            .MaximumLength(500);

        RuleFor(x => x.Slide.CtaText)
            .MaximumLength(100);

        RuleFor(x => x.Slide.CtaLink)
            .MaximumLength(500);

        RuleFor(x => x.Slide.SortOrder)
            .GreaterThanOrEqualTo(0);
    }
}
