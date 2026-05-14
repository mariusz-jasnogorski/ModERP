using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ModERP.Modules.Trucks.Persistence;

public sealed class TruckDbContextDesignTimeFactory : IDesignTimeDbContextFactory<TruckDbContext>
{
    public TruckDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TruckDbContext>();

        optionsBuilder.UseSqlite(
            "Data Source=erp.db",
            sqlite =>
            {
                sqlite.MigrationsAssembly(typeof(TruckDbContext).Assembly.FullName);
                sqlite.MigrationsHistoryTable("__EFMigrationsHistory_Trucks");
            });

        return new TruckDbContext(optionsBuilder.Options);
    }
}
