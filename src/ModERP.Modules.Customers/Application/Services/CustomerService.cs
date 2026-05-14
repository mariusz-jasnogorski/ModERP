using Microsoft.EntityFrameworkCore;
using ModERP.Modules.Customers.Application.Dtos;
using ModERP.Modules.Customers.Application.Persistence;
using ModERP.Modules.Customers.Domain.Entities;

namespace ModERP.Modules.Customers.Application.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly ICustomerDbContext _db;

    public CustomerService(ICustomerDbContext db)
    {
        _db = db;
    }

    public async Task<CustomerResponse?> GetAsync(Guid id, CancellationToken ct)
    {
        var customer = await _db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        return customer is null ? null : Map(customer);
    }
    private static CustomerResponse Map(Customer customer)
        => new(customer.Id, customer.Code, customer.Name, customer.TaxNumber, customer.Email, customer.Address);
}
