using Microsoft.EntityFrameworkCore;
using ModERP.Modules.Trucks.Application.Persistence;
using ModERP.Modules.Trucks.Domain.Entities;

namespace ModERP.Modules.Trucks.Persistence;

public sealed class TruckDbContext : DbContext, ITruckDbContext
{
    public TruckDbContext(DbContextOptions<TruckDbContext> options) : base(options)
    {
    }

    public DbSet<Truck> Trucks => Set<Truck>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TruckDbContext).Assembly);
    }
}
