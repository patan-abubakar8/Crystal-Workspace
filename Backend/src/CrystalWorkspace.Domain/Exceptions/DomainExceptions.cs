namespace CrystalWorkspace.Domain.Exceptions;

/// <summary>
/// Base exception for domain and business rule violations.
/// </summary>
public abstract class DomainException(string message, int statusCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public sealed class NotFoundException(string resourceName, object key)
    : DomainException($"{resourceName} with identifier '{key}' was not found.", 404);

public sealed class ConflictException(string message)
    : DomainException(message, 409);

public sealed class BusinessValidationException : DomainException
{
    public IDictionary<string, string[]> Errors { get; }

    public BusinessValidationException(string message)
        : base(message, 400)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public BusinessValidationException(IDictionary<string, string[]> errors)
        : base("One or more validation failures occurred.", 400)
    {
        Errors = errors;
    }
}
