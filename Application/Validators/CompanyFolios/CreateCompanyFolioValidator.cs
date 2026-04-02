using FluentValidation;
using HotelBooking.API.Application.Commands.CompanyFolios;

namespace HotelBooking.API.Application.Validators.CompanyFolios;

public sealed class CreateCompanyFolioValidator
    : AbstractValidator<CreateCompanyFolioCommand>
{
    public CreateCompanyFolioValidator()
    {
        RuleFor(x => x.Folio.GuestName)
            .NotEmpty().WithMessage("Guest name is required.")
            .MaximumLength(200);

        RuleFor(x => x.Folio.CompanyName)
            .NotEmpty().WithMessage("Company name is required.")
            .MaximumLength(300);

        RuleFor(x => x.Folio.ContactNumber)
            .MaximumLength(50);

        RuleFor(x => x.Folio.Address)
            .MaximumLength(500);
    }
}
