using FluentValidation;
using HotelBooking.API.Application.Commands.Website;

namespace HotelBooking.API.Application.Validators.Website;

public sealed class UpdateWebsiteSettingsValidator
    : AbstractValidator<UpdateWebsiteSettingsCommand>
{
    public UpdateWebsiteSettingsValidator()
    {
        RuleFor(x => x.Settings.HotelName)
            .NotEmpty().WithMessage("Hotel name is required.")
            .MaximumLength(200);

        RuleFor(x => x.Settings.Description)
            .MaximumLength(2000);

        RuleFor(x => x.Settings.Address)
            .MaximumLength(500);

        RuleFor(x => x.Settings.ContactNumber)
            .MaximumLength(50);

        RuleFor(x => x.Settings.Email)
            .MaximumLength(200)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Settings.Email));

        RuleFor(x => x.Settings.LogoUrl)
            .MaximumLength(500);

        RuleFor(x => x.Settings.SecondaryLogoUrl)
            .MaximumLength(500);
    }
}
