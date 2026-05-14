using ModERP.Modules.Customers.Application.Dtos;

namespace ModERP.Modules.Customers.Application.Services;

public interface ICustomerService
{
    Task<CustomerResponse?> GetAsync(Guid id, CancellationToken ct);
   
}
