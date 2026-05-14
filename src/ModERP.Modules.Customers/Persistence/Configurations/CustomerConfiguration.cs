// ============================================================================
// Customer module EF Core mapping.
//
// SQLite does not support schemas in the same way as PostgreSQL or SQL Server,
// so this solution uses a table prefix to simulate module-level persistence
// ownership: customers_Customers.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ModERP.Modules.Customers.Domain.Entities;

namespace ModERP.Modules.Customers.Persistence.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> customer)
    {
        customer.ToTable("customers_Customers");
        customer.HasKey(x => x.Id);
        customer.Property(x => x.Code).HasMaxLength(32).IsRequired();
        customer.HasIndex(x => x.Code).IsUnique();
        customer.Property(x => x.Name).HasMaxLength(200).IsRequired();
        customer.Property(x => x.TaxNumber).HasMaxLength(64);
        customer.Property(x => x.Email).HasMaxLength(320);
        customer.Property(x => x.Address).HasMaxLength(512);
        customer.Property(x => x.CreatedAt).IsRequired();
        customer.Property(x => x.UpdatedAt).IsRequired();
    }
}
