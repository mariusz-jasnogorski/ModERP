using Microsoft.EntityFrameworkCore;
using ModERP.Modules.Trucks.Domain.Entities;

namespace ModERP.Modules.Trucks.Application.Persistence;

public interface ITruckDbContext
{
    DbSet<Truck> Trucks { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
