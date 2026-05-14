using System.Text.RegularExpressions;
using ModERP.Shared.Exceptions;

namespace ModERP.Modules.Customers.Domain.ValueObjects;

public sealed record Email
{
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public string Value { get; }

    private Email(string value) => Value = value;

    public static Email? Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;

        var normalized = value.Trim();
        if (!EmailRegex.IsMatch(normalized)) throw new DomainException("Customer email is invalid.");

        return new Email(normalized);
    }

    public override string ToString() => Value;
}
