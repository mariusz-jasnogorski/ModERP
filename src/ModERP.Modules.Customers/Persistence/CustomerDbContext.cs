// ============================================================================
// Customer module EF Core DbContext.
//
// This context belongs to the Customer module persistence boundary. It can use
// the same physical database connection as other modules while owning only
// Customer-related tables and migrations.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using ModERP.Modules.Customers.Application.Persistence;
using ModERP.Modules.Customers.Domain.Entities;

namespace ModERP.Modules.Customers.Persistence;

public sealed class CustomerDbContext : DbContext, ICustomerDbContext
{
    public CustomerDbContext(DbContextOptions<CustomerDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CustomerDbContext).Assembly);
    }
}
