using System.Security.Cryptography;
using CrystalSpace.Application.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace CrystalSpace.Infrastructure.Services;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    /// <summary>
    /// Directory that holds employee documents. Relative paths resolve against the
    /// content root, so development, tests and deployment all stay consistent.
    /// </summary>
    public string RootPath { get; set; } = "App_Data/employee-documents";
}

/// <summary>
/// Filesystem-backed <see cref="IFileStorage"/>. Keys are generated server-side and
/// scoped by tenant and employee, so a caller can never address another tenant's file.
/// </summary>
public sealed class LocalFileStorage(IOptions<StorageOptions> options, IHostEnvironment environment) : IFileStorage
{
    private const string EmployeeFolder = "employees";

    private string Root =>
        Path.GetFullPath(Path.Combine(
            Path.IsPathRooted(options.Value.RootPath) ? "/" : environment.ContentRootPath,
            options.Value.RootPath));

    public async Task<StoredFile> SaveAsync(
        Guid tenantId, Guid employeeId, byte[] content, string fileName, string contentType,
        CancellationToken ct = default)
    {
        var extension = Path.GetExtension(fileName);
        var key = $"{tenantId:N}/{EmployeeFolder}/{employeeId:N}/{Guid.NewGuid():N}{extension}";
        var path = ResolvePath(key);

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        await File.WriteAllBytesAsync(path, content, ct);

        var checksum = Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();
        return new StoredFile(key, contentType, content.LongLength, checksum);
    }

    public Task<Stream?> OpenAsync(string storageKey, CancellationToken ct = default)
    {
        var path = ResolvePath(storageKey);

        return Task.FromResult<Stream?>(
            File.Exists(path) ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, true) : null);
    }

    public Task DeleteAsync(string storageKey, CancellationToken ct = default)
    {
        var path = ResolvePath(storageKey);

        if (File.Exists(path))
            File.Delete(path);

        return Task.CompletedTask;
    }

    /// <summary>Maps a storage key to an absolute path, rejecting anything outside the root.</summary>
    private string ResolvePath(string storageKey)
    {
        if (string.IsNullOrWhiteSpace(storageKey) ||
            storageKey.Contains("..", StringComparison.Ordinal) ||
            Path.IsPathRooted(storageKey))
            throw new ArgumentException("Invalid storage key", nameof(storageKey));

        var root = Root;
        var path = Path.GetFullPath(Path.Combine(root, storageKey.Replace('/', Path.DirectorySeparatorChar)));

        if (!path.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Storage key escapes the document root", nameof(storageKey));

        return path;
    }
}

/// <summary>
/// Default scan hook: accepts every payload. Replace this registration with a real
/// antivirus integration to make uploads quarantine-aware.
/// </summary>
public sealed class PassThroughFileScanHook : IFileScanHook
{
    public Task EnsureSafeAsync(byte[] content, string fileName, CancellationToken ct = default) =>
        Task.CompletedTask;
}
