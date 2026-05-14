using ModERP.Shared.Pagination;

namespace ModERP.Modules.Customers.Application.Dtos;

public sealed record CustomerResponse(
    Guid Id,
    string Code,
    string Name,
    string? TaxNumber,
    string? Email,
    string? Address);

