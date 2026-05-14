using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ModERP.Api.Filters;
using ModERP.Api.Middleware;
using ModERP.Modules.Customers.Api;
using ModERP.Modules.Customers.Application.Persistence;
using ModERP.Modules.Customers.Application.Services;
using ModERP.Modules.Customers.Persistence;
using ModERP.Modules.Trucks.Api;
using ModERP.Modules.Trucks.Application.Persistence;
using ModERP.Modules.Trucks.Application.Services;
using ModERP.Modules.Trucks.Application.Validators;
using ModERP.Modules.Trucks.Persistence;

var builder = WebApplication.CreateBuilder(args);

var databasePath = Path.Combine(builder.Environment.ContentRootPath, "erp.db");

if (!File.Exists(databasePath))
{
    throw new FileNotFoundException(
        "The SQLite database file 'erp.db' was not found. " +
        "It should be included in the ModERP.Api project folder.",
        databasePath);
}

var connectionString = $"Data Source={databasePath}";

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

app.Run();

public partial class Program { }
