using FluentValidation;
using HotelBooking.API.Application.Commands.Maintenance;
using HotelBooking.API.Domain.Enums;

namespace HotelBooking.API.Application.Validators.Maintenance;

public sealed class UpdateMaintenanceStatusValidator
    : AbstractValidator<UpdateMaintenanceStatusCommand>
{
    private static readonly string[] ValidStatuses = Enum.GetNames<MaintenanceStatus>();

    public UpdateMaintenanceStatusValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Maintenance request ID is required.");

        RuleFor(x => x.Dto.Status)
            .NotEmpty().WithMessage("Status is required.")
            .Must(s => ValidStatuses.Contains(s, StringComparer.OrdinalIgnoreCase))
            .WithMessage($"Invalid status. Valid values: {string.Join(", ", ValidStatuses)}.");
    }
}
