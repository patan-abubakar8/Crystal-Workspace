namespace CrystalSpace.Domain.Entities;

using CrystalSpace.Domain.Common;

public class ClientFeedback : TenantEntity
{
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public int? Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public string? RelatedItem { get; set; }
    public string Status { get; set; } = "Submitted";
    public string? InternalResponse { get; set; }
    public string? ClientVisibleResponse { get; set; }
}
