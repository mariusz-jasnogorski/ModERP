using Xunit;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ModERP.Modules.Customers.Persistence;
using ModERP.Modules.Trucks.Persistence;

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
                options.UseSqlite(_connection));

            services.AddDbContext<CustomerDbContext>(options =>
                options.UseSqlite(_connection));

            CreateSchemaAndSeedData(_connection);
        });
    }

    private static void CreateSchemaAndSeedData(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();

        command.CommandText = """
            CREATE TABLE IF NOT EXISTS trucks_Trucks (
                Id TEXT NOT NULL PRIMARY KEY,
                Code TEXT NOT NULL,
                Name TEXT NOT NULL,
                Status TEXT NOT NULL,
                Description TEXT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NOT NULL
            );

            CREATE UNIQUE INDEX IF NOT EXISTS IX_trucks_Trucks_Code
            ON trucks_Trucks (Code);

            CREATE TABLE IF NOT EXISTS customers_Customers (
                Id TEXT NOT NULL PRIMARY KEY,
                Code TEXT NOT NULL,
                Name TEXT NOT NULL,
                TaxNumber TEXT NULL,
                Email TEXT NULL,
                Address TEXT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NOT NULL
            );

            CREATE UNIQUE INDEX IF NOT EXISTS IX_customers_Customers_Code
            ON customers_Customers (Code);

            INSERT INTO trucks_Trucks
                (Id, Code, Name, Status, Description, CreatedAt, UpdatedAt)
            VALUES
                ('11111111-1111-1111-1111-111111111111', 'TRK001', 'Volvo FH16', 'Loading', 'Long-distance heavy cargo truck.', '2026-01-01 08:00:00+00:00', '2026-01-01 08:00:00+00:00'),
                ('22222222-2222-2222-2222-222222222222', 'TRK002', 'Scania R500', 'ToJob', 'Truck currently assigned to a delivery job.', '2026-01-01 08:00:00+00:00', '2026-01-01 08:00:00+00:00'),
                ('33333333-3333-3333-3333-333333333333', 'TRK003', 'MAN TGX', 'AtJob', 'Truck located at customer site.', '2026-01-01 08:00:00+00:00', '2026-01-01 08:00:00+00:00'),
                ('44444444-4444-4444-4444-444444444444', 'TRK004', 'DAF XF', 'Returning', 'Truck returning to the logistics base.', '2026-01-01 08:00:00+00:00', '2026-01-01 08:00:00+00:00'),
                ('55555555-5555-5555-5555-555555555555', 'TRK005', 'Mercedes Actros', 'OutOfService', 'Truck temporarily unavailable due to scheduled maintenance.', '2026-01-01 08:00:00+00:00', '2026-01-01 08:00:00+00:00');

            INSERT INTO customers_Customers
                (Id, Code, Name, TaxNumber, Email, Address, CreatedAt, UpdatedAt)
            VALUES
                ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', 'CUS001', 'Northwind Manufacturing', 'PL1234567890', 'orders@northwind.example', 'Industrial Street 10, Warsaw, Poland', '2026-01-01 08:00:00+00:00', '2026-01-01 08:00:00+00:00'),
                ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', 'CUS002', 'Contoso Logistics', 'PL9876543210', 'dispatch@contoso.example', 'Logistics Park 5, Poznan, Poland', '2026-01-01 08:00:00+00:00', '2026-01-01 08:00:00+00:00'),
                ('cccccccc-cccc-cccc-cccc-cccccccccccc', 'CUS003', 'Fabrikam Construction', 'PL4567891230', 'site.office@fabrikam.example', 'Construction Avenue 22, Krakow, Poland', '2026-01-01 08:00:00+00:00', '2026-01-01 08:00:00+00:00'),
                ('dddddddd-dddd-dddd-dddd-dddddddddddd', 'CUS004', 'Alpine Retail Group', 'PL3216549870', 'supply@alpine.example', 'Retail Road 14, Gdansk, Poland', '2026-01-01 08:00:00+00:00', '2026-01-01 08:00:00+00:00');
            """;

        command.ExecuteNonQuery();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _connection.Dispose();
    }
}
