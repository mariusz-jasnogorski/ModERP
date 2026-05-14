using Microsoft.EntityFrameworkCore;
using ModERP.Modules.Customers.Domain.Entities;

namespace ModERP.Modules.Customers.Application.Persistence;

public interface ICustomerDbContext
{
    DbSet<Customer> Customers { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
