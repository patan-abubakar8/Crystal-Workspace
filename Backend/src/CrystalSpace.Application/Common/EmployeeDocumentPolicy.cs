namespace CrystalSpace.Application.Common;

/// <summary>
/// Upload rules for employee documents. Kept in the application layer so the API,
/// the service and the tests all enforce the same limits.
/// </summary>
public static class EmployeeDocumentPolicy
{
    public const long MaxBytes = 10 * 1024 * 1024;

    public static readonly IReadOnlyList<string> AllowedExtensions =
        [".pdf", ".png", ".jpg", ".jpeg", ".doc", ".docx"];

    public static readonly IReadOnlyDictionary<string, string> ContentTypes =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [".pdf"] = "application/pdf",
            [".png"] = "image/png",
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".doc"] = "application/msword",
            [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
        };

    /// <summary>Returns the normalised extension, or <c>null</c> when the type is not allowed.</summary>
    public static string? NormalizeExtension(string? fileName)
    {
        var extension = Path.GetExtension(fileName ?? string.Empty);
        return AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase)
            ? extension.ToLowerInvariant()
            : null;
    }

    public static string ContentTypeFor(string extension) =>
        ContentTypes.TryGetValue(extension, out var contentType)
            ? contentType
            : "application/octet-stream";
}
