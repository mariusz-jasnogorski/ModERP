namespace ModERP.Shared.Pagination;

public abstract record PagedRequest(
    string? SortBy = null,
    string? SortDirection = "asc",
    int Page = 1,
    int PageSize = 20);
