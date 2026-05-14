using ModERP.Modules.Trucks.Application.Dtos;
using ModERP.Shared.Pagination;

namespace ModERP.Modules.Trucks.Application.Services;

public interface ITruckService
{
    Task<TruckResponse> CreateAsync(CreateTruckRequest request, CancellationToken ct);
    Task<TruckResponse?> GetAsync(Guid id, CancellationToken ct);
    Task<PagedResponse<TruckResponse>> QueryAsync(TruckQuery query, CancellationToken ct);
    Task<TruckResponse?> UpdateAsync(Guid id, UpdateTruckRequest request, CancellationToken ct);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct);
}
