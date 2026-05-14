using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ModERP.Api.Filters;
using ModERP.Api.Middleware;
using ModERP.Modules.Customers.Api;
using ModERP.Modules.Customers.Application.Persistence;
using ModERP.Modules.Customers.Application.Services;
using ModERP.Modules.Customers.Domain.Entities;
using ModERP.Modules.Customers.Persistence;
using ModERP.Modules.Trucks.Api;
using ModERP.Modules.Trucks.Application.Persistence;
using ModERP.Modules.Trucks.Application.Services;
using ModERP.Modules.Trucks.Application.Validators;
using ModERP.Modules.Trucks.Domain.Entities;
using ModERP.Modules.Trucks.Domain.Enums;
using ModERP.Modules.Trucks.Persistence;

var builder = WebApplication.CreateBuilder(args);

var databasePath = Path.Combine(builder.Environment.ContentRootPath, "erp.db");
Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);

var configuredConnectionString = builder.Configuration.GetConnectionString("Default");
var connectionString = string.IsNullOrWhiteSpace(configuredConnectionString)
    ? $"Data Source={databasePath}"
    : configuredConnectionString.Replace(
        "Data Source=erp.db",
        $"Data Source={databasePath}",
        StringComparison.OrdinalIgnoreCase);

builder.Services.AddDbContext<TruckDbContext>(options =>
    options.UseSqlite(
        connectionString,
        sqlite =>
        {
            sqlite.MigrationsAssembly(typeof(TruckDbContext).Assembly.FullName);
            sqlite.MigrationsHistoryTable("__EFMigrationsHistory_Trucks");
        }));

builder.Services.AddDbContext<CustomerDbContext>(options =>
    options.UseSqlite(
        connectionString,
        sqlite =>
        {
            sqlite.MigrationsAssembly(typeof(CustomerDbContext).Assembly.FullName);
            sqlite.MigrationsHistoryTable("__EFMigrationsHistory_Customers");
        }));

builder.Services.AddScoped<ITruckDbContext>(sp => sp.GetRequiredService<TruckDbContext>());
builder.Services.AddScoped<ICustomerDbContext>(sp => sp.GetRequiredService<CustomerDbContext>());

builder.Services.AddScoped<ITruckService, TruckService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateTruckRequestValidator>();

builder.Services
    .AddControllers(options => options.Filters.Add<FluentValidationActionFilter>())
    .AddApplicationPart(typeof(TrucksController).Assembly)
    .AddApplicationPart(typeof(CustomersController).Assembly)
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<ProblemDetailsExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var truckDb = scope.ServiceProvider.GetRequiredService<TruckDbContext>();
    var customerDb = scope.ServiceProvider.GetRequiredService<CustomerDbContext>();

    await truckDb.Database.MigrateAsync();
    await customerDb.Database.MigrateAsync();

    if (!await truckDb.Trucks.AnyAsync())
    {
        truckDb.Trucks.AddRange(
            Truck.Create("TRK001", "Volvo FH16", TruckStatus.Loading, "Long-distance heavy cargo truck."),
            Truck.Create("TRK002", "Scania R500", TruckStatus.ToJob, "Truck currently assigned to a delivery job."),
            Truck.Create("TRK003", "MAN TGX", TruckStatus.AtJob, "Truck located at customer site."),
            Truck.Create("TRK004", "DAF XF", TruckStatus.Returning, "Truck returning to the logistics base."),
            Truck.Create("TRK005", "Mercedes Actros", TruckStatus.OutOfService, "Truck temporarily unavailable due to scheduled maintenance."));

        await truckDb.SaveChangesAsync();
    }

    if (!await customerDb.Customers.AnyAsync())
    {
        customerDb.Customers.AddRange(
            Customer.Create("CUS001", "Northwind Manufacturing", "PL1234567890", "orders@northwind.example", "Industrial Street 10, Warsaw, Poland"),
            Customer.Create("CUS002", "Contoso Logistics", "PL9876543210", "dispatch@contoso.example", "Logistics Park 5, Poznan, Poland"),
            Customer.Create("CUS003", "Fabrikam Construction", "PL4567891230", "site.office@fabrikam.example", "Construction Avenue 22, Krakow, Poland"),
            Customer.Create("CUS004", "Alpine Retail Group", "PL3216549870", "supply@alpine.example", "Retail Road 14, Gdansk, Poland"));

        await customerDb.SaveChangesAsync();
    }
}

app.Run();

public partial class Program { }
