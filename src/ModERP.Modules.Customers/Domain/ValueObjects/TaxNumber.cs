using System.Text.RegularExpressions;
using ModERP.Shared.Exceptions;

namespace ModERP.Modules.Customers.Domain.ValueObjects;

public sealed record TaxNumber
{
    private static readonly Regex TaxNumberRegex = new(@"^[a-zA-Z0-9\-]+$", RegexOptions.Compiled);

    public string Value { get; }

    private TaxNumber(string value) => Value = value;

    public static TaxNumber? Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;

        var normalized = value.Trim();
        if (!TaxNumberRegex.IsMatch(normalized)) throw new DomainException("Customer tax number may contain only letters, digits and hyphens.");

        return new TaxNumber(normalized);
    }

    public override string ToString() => Value;
}
