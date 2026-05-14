using FluentValidation;
using ModERP.Modules.Trucks.Application.Dtos;

namespace ModERP.Modules.Trucks.Application.Validators;

public sealed class CreateTruckRequestValidator : AbstractValidator<CreateTruckRequest>
{
    public CreateTruckRequestValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(32).Matches("^[a-zA-Z0-9]+$");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Description).MaximumLength(1024);
        RuleFor(x => x.Status).IsInEnum();
    }
}

public sealed class UpdateTruckRequestValidator : AbstractValidator<UpdateTruckRequest>
{
    public UpdateTruckRequestValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(32).Matches("^[a-zA-Z0-9]+$");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Description).MaximumLength(1024);
        RuleFor(x => x.Status).IsInEnum();
    }
}

public sealed class TruckQueryValidator : AbstractValidator<TruckQuery>
{
    private static readonly string[] SortFields = ["code", "name", "status", "createdAt", "updatedAt"];
    private static readonly string[] SortDirections = ["asc", "desc"];

    public TruckQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.SortBy).Must(x => x is null || SortFields.Contains(x, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Unsupported sort field.");
        RuleFor(x => x.SortDirection).Must(x => x is null || SortDirections.Contains(x, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Sort direction must be 'asc' or 'desc'.");
    }
}
