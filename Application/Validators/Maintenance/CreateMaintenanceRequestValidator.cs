using FluentValidation;
using HotelBooking.API.Application.Commands.Maintenance;
using HotelBooking.API.Domain.Enums;

namespace HotelBooking.API.Application.Validators.Maintenance;

public sealed class CreateMaintenanceRequestValidator
    : AbstractValidator<CreateMaintenanceRequestCommand>
{
    private static readonly string[] ValidPriorities = Enum.GetNames<MaintenancePriority>();

    public CreateMaintenanceRequestValidator()
    {
        RuleFor(x => x.Request.RoomId)
            .GreaterThan(0).WithMessage("Room is required.");

        RuleFor(x => x.Request.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Request.Description)
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters.")
            .When(x => x.Request.Description is not null);

        RuleFor(x => x.Request.Priority)
            .NotEmpty().WithMessage("Priority is required.")
            .Must(p => ValidPriorities.Contains(p, StringComparer.OrdinalIgnoreCase))
            .WithMessage($"Invalid priority. Valid values: {string.Join(", ", ValidPriorities)}.");

        When(x => x.Request.IsBlockingRoom, () =>
        {
            RuleFor(x => x.Request.BlockStart)
                .NotNull().WithMessage("Block start date is required when blocking the room.");

            RuleFor(x => x.Request.BlockEnd)
                .NotNull().WithMessage("Block end date is required when blocking the room.")
                .GreaterThan(x => x.Request.BlockStart)
                .WithMessage("Block end date must be after block start date.")
                .When(x => x.Request.BlockStart is not null);
        });
    }
}
