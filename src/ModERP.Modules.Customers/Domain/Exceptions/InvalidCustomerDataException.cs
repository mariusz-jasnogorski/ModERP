using ModERP.Shared.Exceptions;

namespace ModERP.Modules.Customers.Domain.Exceptions;

public sealed class InvalidCustomerDataException : DomainException
{
    public InvalidCustomerDataException(string message) : base(message) { }
}
