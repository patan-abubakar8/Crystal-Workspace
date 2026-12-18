namespace CrystalSpace.Application.Interfaces;

/// <summary>Result of persisting a binary document.</summary>
public sealed record StoredFile(string StorageKey, string ContentType, long SizeBytes, string ChecksumSha256);

/// <summary>
/// Binary storage for employee documents. The API streams files back through an
/// authorised endpoint, so implementations never need public URLs.
/// </summary>
public interface IFileStorage
{
    Task<StoredFile> SaveAsync(
        Guid tenantId, Guid employeeId, byte[] content, string fileName, string contentType,
        CancellationToken ct = default);

    /// <summary>Opens a stored document, or returns <c>null</c> when the object is gone.</summary>
    Task<Stream?> OpenAsync(string storageKey, CancellationToken ct = default);

    Task DeleteAsync(string storageKey, CancellationToken ct = default);
}

/// <summary>
/// Hook for malware scanning. The default implementation accepts every payload;
/// a deployment can replace it with a real scanner without touching the module.
/// </summary>
public interface IFileScanHook
{
    Task EnsureSafeAsync(byte[] content, string fileName, CancellationToken ct = default);
}
