using System.Text.RegularExpressions;
using ModERP.Modules.Customers.Domain.Exceptions;
using CustomerEmail = ModERP.Modules.Customers.Domain.ValueObjects.Email;
using CustomerTaxNumber = ModERP.Modules.Customers.Domain.ValueObjects.TaxNumber;
using ModERP.Shared.Abstractions;

namespace ModERP.Modules.Customers.Domain.Entities;

public sealed class Customer : IEntity
{
    private static readonly Regex CodeRegex = new("^[a-zA-Z0-9]+$", RegexOptions.Compiled);

    private Customer() { }

    public Guid Id { get; private set; }
    public string Code { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public string? TaxNumber { get; private set; }
    public string? Email { get; private set; }
    public string? Address { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static Customer Create(string code, string name, string? taxNumber, string? email, string? address)
    {
        ValidateCode(code);
        ValidateName(name);

        var now = DateTimeOffset.UtcNow;

        return new Customer
        {
            Id = Guid.NewGuid(),
            Code = code.Trim(),
            Name = name.Trim(),
            TaxNumber = CustomerTaxNumber.Create(taxNumber)?.Value,
            Email = CustomerEmail.Create(email)?.Value,
            Address = Normalize(address),
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    public void UpdateDetails(string code, string name, string? taxNumber, string? email, string? address)
    {
        ValidateCode(code);
        ValidateName(name);

        Code = code.Trim();
        Name = name.Trim();
        TaxNumber = CustomerTaxNumber.Create(taxNumber)?.Value;
        Email = CustomerEmail.Create(email)?.Value;
        Address = Normalize(address);
        Touch();
    }

    private static void ValidateCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) throw new InvalidCustomerDataException("Customer code is required.");
        if (!CodeRegex.IsMatch(code.Trim())) throw new InvalidCustomerDataException("Customer code must be alphanumeric.");
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new InvalidCustomerDataException("Customer name is required.");
    }

    private static string? Normalize(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private void Touch() => UpdatedAt = DateTimeOffset.UtcNow;
}
