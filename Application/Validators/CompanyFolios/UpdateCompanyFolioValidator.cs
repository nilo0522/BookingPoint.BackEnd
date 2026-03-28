using FluentValidation;
using HotelBooking.API.Application.Commands.CompanyFolios;

namespace HotelBooking.API.Application.Validators.CompanyFolios;

public sealed class UpdateCompanyFolioValidator
    : AbstractValidator<UpdateCompanyFolioCommand>
{
    public UpdateCompanyFolioValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Folio ID is required.");

        RuleFor(x => x.Folio.GuestName)
            .NotEmpty().WithMessage("Guest name is required.")
            .MaximumLength(200);

        RuleFor(x => x.Folio.NumberOfGuests)
            .InclusiveBetween(1, 100)
            .WithMessage("Number of guests must be between 1 and 100.");

        RuleFor(x => x.Folio.CompanyName)
            .NotEmpty().WithMessage("Company name is required.")
            .MaximumLength(300);

        RuleFor(x => x.Folio.ContactNumber)
            .MaximumLength(50);

        RuleFor(x => x.Folio.Address)
            .MaximumLength(500);

        RuleFor(x => x.Folio.BillingArrangement)
            .MaximumLength(500);

        RuleFor(x => x.Folio.Remarks)
            .MaximumLength(1000);

        RuleFor(x => x.Folio.LessDeposit)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Deposit amount cannot be negative.");

        RuleFor(x => x.Folio.IncidentalFee)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Incidental fee cannot be negative.");

        RuleFor(x => x.Folio.Items)
            .NotEmpty().WithMessage("At least one charge item is required.");

        RuleForEach(x => x.Folio.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ChargeDate)
                .NotEmpty().WithMessage("Charge date is required.");

            item.RuleFor(i => i.ChargeDescription)
                .NotEmpty().WithMessage("Charge description is required.")
                .MaximumLength(300);

            item.RuleFor(i => i.Amount)
                .GreaterThan(0).WithMessage("Charge amount must be greater than 0.");

            item.RuleFor(i => i.ReferenceNumber)
                .MaximumLength(100);
        });
    }
}
