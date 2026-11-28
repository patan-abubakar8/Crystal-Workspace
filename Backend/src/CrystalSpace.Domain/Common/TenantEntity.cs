namespace CrystalSpace.Domain.Common;

public abstract class TenantEntity : BaseEntity, ITenantScoped
{
    public Guid TenantId { get; set; }
}
