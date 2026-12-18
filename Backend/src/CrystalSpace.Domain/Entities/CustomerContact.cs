namespace CrystalSpace.Domain.Entities;

using CrystalSpace.Domain.Common;

public class CustomerContact : TenantEntity
{
    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Role { get; set; }
    public bool PortalEligible { get; set; }
    public bool IsActive { get; set; } = true;
}
