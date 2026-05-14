using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ModERP.Modules.Customers.Persistence;

public sealed class CustomerDbContextDesignTimeFactory : IDesignTimeDbContextFactory<CustomerDbContext>
{
    public CustomerDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<CustomerDbContext>();

        optionsBuilder.UseSqlite(
            "Data Source=erp.db",
            sqlite =>
            {
                sqlite.MigrationsAssembly(typeof(CustomerDbContext).Assembly.FullName);
                sqlite.MigrationsHistoryTable("__EFMigrationsHistory_Customers");
            });

        return new CustomerDbContext(optionsBuilder.Options);
    }
}
