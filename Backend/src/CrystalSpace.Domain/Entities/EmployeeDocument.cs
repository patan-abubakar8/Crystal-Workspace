using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class EmployeeDocument : TenantEntity
{
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public DocumentType Type { get; set; } = DocumentType.Other;
    public string Title { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public DateTime? IssuedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Object key when the binary is stored by the platform instead of linked externally.</summary>
    public string? StorageKey { get; set; }
    public string? ContentType { get; set; }
    public long? SizeBytes { get; set; }
    public string? ChecksumSha256 { get; set; }
    public bool IsVerified { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public string? VerifiedBy { get; set; }
    public string? UploadedBy { get; set; }
    public Guid? UploadedByUserId { get; set; }
    public string? Notes { get; set; }
}
