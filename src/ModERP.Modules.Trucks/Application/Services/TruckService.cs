using Microsoft.EntityFrameworkCore;
using ModERP.Modules.Trucks.Application.Dtos;
using ModERP.Modules.Trucks.Application.Persistence;
using ModERP.Modules.Trucks.Domain.Entities;
using ModERP.Shared.Pagination;

namespace ModERP.Modules.Trucks.Application.Services;

public sealed class TruckService : ITruckService
{
    private readonly ITruckDbContext _db;

    public TruckService(ITruckDbContext db)
    {
        _db = db;
    }

    public async Task<TruckResponse> CreateAsync(CreateTruckRequest request, CancellationToken ct)
    {
        var normalizedCode = request.Code.Trim();

        var codeExists = await _db.Trucks
            .AnyAsync(x => x.Code == normalizedCode, ct);

        if (codeExists)
            throw new InvalidOperationException("Truck code must be unique.");

        var truck = Truck.Create(request.Code, request.Name, request.Status, request.Description);

        _db.Trucks.Add(truck);
        await _db.SaveChangesAsync(ct);

        return Map(truck);
    }

    public async Task<TruckResponse?> GetAsync(Guid id, CancellationToken ct)
    {
        var truck = await _db.Trucks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        return truck is null ? null : Map(truck);
    }

    public async Task<PagedResponse<TruckResponse>> QueryAsync(TruckQuery query, CancellationToken ct)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        IQueryable<Truck> trucks = _db.Trucks.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Code))
        {
            var code = query.Code.Trim();
            trucks = trucks.Where(x => x.Code.Contains(code));
        }

        if (!string.IsNullOrWhiteSpace(query.Name))
        {
            var name = query.Name.Trim();
            trucks = trucks.Where(x => x.Name.Contains(name));
        }

        if (query.Status is not null)
        {
            trucks = trucks.Where(x => x.Status == query.Status);
        }

        var descending = string.Equals(query.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        trucks = query.SortBy?.ToLowerInvariant() switch
        {
            "name" => descending ? trucks.OrderByDescending(x => x.Name) : trucks.OrderBy(x => x.Name),
            "status" => descending ? trucks.OrderByDescending(x => x.Status) : trucks.OrderBy(x => x.Status),
            "createdat" => descending ? trucks.OrderByDescending(x => x.CreatedAt) : trucks.OrderBy(x => x.CreatedAt),
            _ => descending ? trucks.OrderByDescending(x => x.Code) : trucks.OrderBy(x => x.Code)
        };

        var total = await trucks.CountAsync(ct);

        var items = await trucks
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new TruckResponse(x.Id, x.Code, x.Name, x.Status, x.Description))
            .ToListAsync(ct);

        return new PagedResponse<TruckResponse>(items, page, pageSize, total);
    }

    public async Task<TruckResponse?> UpdateAsync(Guid id, UpdateTruckRequest request, CancellationToken ct)
    {
        var truck = await _db.Trucks.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (truck is null)
            return null;

        var normalizedCode = request.Code.Trim();

        var codeTaken = await _db.Trucks
            .AnyAsync(x => x.Code == normalizedCode && x.Id != id, ct);

        if (codeTaken)
            throw new InvalidOperationException("Truck code must be unique.");

        truck.UpdateDetails(request.Code, request.Name, request.Description);
        truck.ChangeStatus(request.Status);

        await _db.SaveChangesAsync(ct);

        return Map(truck);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var truck = await _db.Trucks.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (truck is null)
            return false;

        _db.Trucks.Remove(truck);
        await _db.SaveChangesAsync(ct);

        return true;
    }

    private static TruckResponse Map(Truck truck)
        => new(truck.Id, truck.Code, truck.Name, truck.Status, truck.Description);
}
