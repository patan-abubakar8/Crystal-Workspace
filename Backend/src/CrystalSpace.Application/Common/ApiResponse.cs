namespace CrystalSpace.Application.Common;

/// <summary>Uniform response envelope returned by every endpoint.</summary>
public sealed record ApiResponse<T>(
    bool Success,
    T? Data,
    string? Message = null,
    IReadOnlyDictionary<string, string[]>? Errors = null)
{
    public static ApiResponse<T> Ok(T data, string? message = null) => new(true, data, message);

    public static ApiResponse<T> Fail(string message, IReadOnlyDictionary<string, string[]>? errors = null) =>
        new(false, default, message, errors);
}

/// <summary>Result of an operation that has no meaningful payload.</summary>
public sealed record OperationResult(string Message)
{
    public static OperationResult Done(string message = "Operation completed successfully") => new(message);
}
