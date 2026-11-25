namespace CrystalWorkspace.Application.Common;

/// <summary>
/// Standardized API envelope for all endpoints.
/// </summary>
public sealed record ApiResponse<T>(
    bool Success,
    T? Data,
    string? Message = null,
    IDictionary<string, string[]>? Errors = null)
{
    public static ApiResponse<T> Ok(T data, string? message = null) =>
        new(true, data, message);

    public static ApiResponse<T> Fail(string message, IDictionary<string, string[]>? errors = null) =>
        new(false, default, message, errors);
}

/// <summary>
/// Standardized paginated response container.
/// </summary>
public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}
