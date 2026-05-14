using System.Text.RegularExpressions;
using ModERP.Modules.Trucks.Domain.Enums;
using ModERP.Modules.Trucks.Domain.Exceptions;
using ModERP.Modules.Trucks.Domain.Rules;
using ModERP.Shared.Abstractions;
using ModERP.Shared.Exceptions;

namespace ModERP.Modules.Trucks.Domain.Entities;

public sealed class Truck : IEntity
{
    private static readonly Regex CodeRegex = new("^[a-zA-Z0-9]+$", RegexOptions.Compiled);

    private Truck() { }

    public Guid Id { get; private set; }
    public string Code { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public TruckStatus Status { get; private set; }
    public string? Description { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static Truck Create(string code, string name, TruckStatus status, string? description)
    {
        ValidateCode(code);
        ValidateName(name);

        var now = DateTimeOffset.UtcNow;

        return new Truck
        {
            Id = Guid.NewGuid(),
            Code = code.Trim(),
            Name = name.Trim(),
            Status = status,
            Description = NormalizeDescription(description),
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    public void UpdateDetails(string code, string name, string? description)
    {
        ValidateCode(code);
        ValidateName(name);

        Code = code.Trim();
        Name = name.Trim();
        Description = NormalizeDescription(description);
        Touch();
    }

    // Changes the Truck status only when the domain transition rules allow it.
    public void ChangeStatus(TruckStatus nextStatus)
    {
        if (!CanTransitionTo(nextStatus))
            throw new InvalidTruckStatusTransitionException(Status, nextStatus);

        Status = nextStatus;
        Touch();
    }

    public bool CanTransitionTo(TruckStatus nextStatus)
        => TruckStatusTransitionRules.CanTransition(Status, nextStatus);

    private static void ValidateCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) throw new DomainException("Truck code is required.");
        if (!CodeRegex.IsMatch(code.Trim())) throw new DomainException("Truck code must be alphanumeric.");
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Truck name is required.");
    }

    private static string? NormalizeDescription(string? description)
        => string.IsNullOrWhiteSpace(description) ? null : description.Trim();

    private void Touch() => UpdatedAt = DateTimeOffset.UtcNow;
}
