namespace CrystalSpace.Domain.Entities;

using CrystalSpace.Domain.Common;

public class CustomerPortalUser : TenantEntity
{
    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public Guid? UserId { get; set; }
    public Guid? ContactId { get; set; }
    public CustomerContact? Contact { get; set; }
    public bool IsActive { get; set; }
    public DateTime? InvitedAt { get; set; }
    public DateTime? ActivatedAt { get; set; }
}
