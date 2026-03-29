using FluentValidation;
using HotelBooking.API.Application.Commands.Website;

namespace HotelBooking.API.Application.Validators.Website;

public sealed class CreateSocialLinkValidator
    : AbstractValidator<CreateSocialLinkCommand>
{
    public CreateSocialLinkValidator()
    {
        RuleFor(x => x.Link.Platform)
            .NotEmpty().WithMessage("Platform is required.")
            .MaximumLength(50);

        RuleFor(x => x.Link.Url)
            .NotEmpty().WithMessage("URL is required.")
            .MaximumLength(500);

        RuleFor(x => x.Link.SortOrder)
            .GreaterThanOrEqualTo(0);
    }
}

public sealed class UpdateSocialLinkValidator
    : AbstractValidator<UpdateSocialLinkCommand>
{
    public UpdateSocialLinkValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Link.Platform)
            .NotEmpty().WithMessage("Platform is required.")
            .MaximumLength(50);

        RuleFor(x => x.Link.Url)
            .NotEmpty().WithMessage("URL is required.")
            .MaximumLength(500);

        RuleFor(x => x.Link.SortOrder)
            .GreaterThanOrEqualTo(0);
    }
}
