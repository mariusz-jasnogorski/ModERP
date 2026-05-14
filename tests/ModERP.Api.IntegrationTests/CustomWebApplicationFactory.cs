using Xunit;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ModERP.Modules.Trucks.Persistence;
using ModERP.Modules.Customers.Persistence;

namespace ModERP.Api.IntegrationTests;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>, IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();

        builder.ConfigureServices(services =>
        {
            var descriptors = services
                .Where(d =>
                    d.ServiceType == typeof(DbContextOptions<TruckDbContext>) ||
                    d.ServiceType == typeof(DbContextOptions<CustomerDbContext>))
                .ToList();

            foreach (var descriptor in descriptors)
                services.Remove(descriptor);

            services.AddDbContext<TruckDbContext>(options =>
                options.UseSqlite(
                    _connection,
                    sqlite =>
                    {
                        sqlite.MigrationsAssembly(typeof(TruckDbContext).Assembly.FullName);
                        sqlite.MigrationsHistoryTable("__EFMigrationsHistory_Trucks");
                    }));

            services.AddDbContext<CustomerDbContext>(options =>
                options.UseSqlite(
                    _connection,
                    sqlite =>
                    {
                        sqlite.MigrationsAssembly(typeof(CustomerDbContext).Assembly.FullName);
                        sqlite.MigrationsHistoryTable("__EFMigrationsHistory_Customers");
                    }));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _connection.Dispose();
    }
}
