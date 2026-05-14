using ModERP.Modules.Trucks.Domain.Enums;
using ModERP.Shared.Pagination;

namespace ModERP.Modules.Trucks.Application.Dtos;

public sealed record TruckResponse(Guid Id, string Code, string Name, TruckStatus Status, string? Description);
public sealed record CreateTruckRequest(string Code, string Name, TruckStatus Status, string? Description);
public sealed record UpdateTruckRequest(string Code, string Name, TruckStatus Status, string? Description);

public sealed record TruckQuery(
    string? Code,
    string? Name,
    TruckStatus? Status,
    string? SortBy = "code",
    string? SortDirection = "asc",
    int Page = 1,
    int PageSize = 20) : PagedRequest(SortBy, SortDirection, Page, PageSize);
