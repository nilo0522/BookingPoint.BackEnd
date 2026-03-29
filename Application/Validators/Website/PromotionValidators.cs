using FluentValidation;
using HotelBooking.API.Application.Commands.Website;

namespace HotelBooking.API.Application.Validators.Website;

public sealed class CreatePromotionValidator
    : AbstractValidator<CreatePromotionCommand>
{
    public CreatePromotionValidator()
    {
        RuleFor(x => x.Promotion.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(300);

        RuleFor(x => x.Promotion.Description)
            .MaximumLength(2000);

        RuleFor(x => x.Promotion.ImageUrl)
            .MaximumLength(500);

        RuleFor(x => x.Promotion.Tag)
            .MaximumLength(100);

        RuleFor(x => x.Promotion.CtaText)
            .MaximumLength(100);

        RuleFor(x => x.Promotion.CtaLink)
            .MaximumLength(500);

        RuleFor(x => x.Promotion.EndDate)
            .GreaterThan(x => x.Promotion.StartDate)
            .When(x => x.Promotion.StartDate.HasValue && x.Promotion.EndDate.HasValue)
            .WithMessage("End date must be after start date.");
    }
}

public sealed class UpdatePromotionValidator
    : AbstractValidator<UpdatePromotionCommand>
{
    public UpdatePromotionValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Promotion.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(300);

        RuleFor(x => x.Promotion.Description)
            .MaximumLength(2000);

        RuleFor(x => x.Promotion.ImageUrl)
            .MaximumLength(500);

        RuleFor(x => x.Promotion.Tag)
            .MaximumLength(100);

        RuleFor(x => x.Promotion.CtaText)
            .MaximumLength(100);

        RuleFor(x => x.Promotion.CtaLink)
            .MaximumLength(500);

        RuleFor(x => x.Promotion.EndDate)
            .GreaterThan(x => x.Promotion.StartDate)
            .When(x => x.Promotion.StartDate.HasValue && x.Promotion.EndDate.HasValue)
            .WithMessage("End date must be after start date.");
    }
}
