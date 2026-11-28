namespace CrystalSpace.Application.Common;

/// <summary>Base exception carrying the HTTP status code the API should return.</summary>
public class AppException : Exception
{
    public AppException(string message, int statusCode = 400, IReadOnlyDictionary<string, string[]>? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        Errors = errors;
    }

    public int StatusCode { get; }
    public IReadOnlyDictionary<string, string[]>? Errors { get; }
}

public sealed class AppValidationException : AppException
{
    public AppValidationException(string message, IReadOnlyDictionary<string, string[]>? errors = null)
        : base(message, 422, errors) { }

    public AppValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred", 422, errors) { }
}

public sealed class NotFoundException(string message = "Resource not found") : AppException(message, 404);

public sealed class ConflictException(string message) : AppException(message, 409);

public sealed class ForbiddenException(string message = "You do not have permission to perform this action") : AppException(message, 403);

public sealed class AuthenticationException(string message = "Invalid credentials") : AppException(message, 401);

public sealed class BusinessRuleException(string message) : AppException(message, 400);
