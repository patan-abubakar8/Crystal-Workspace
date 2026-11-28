using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class Offer : TenantEntity
{
    public Guid ApplicationId { get; set; }
    public JobApplication? Application { get; set; }
    public Guid CandidateId { get; set; }
    public Candidate? Candidate { get; set; }
    public string Position { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public string Currency { get; set; } = "USD";
    public DateOnly JoiningDate { get; set; }
    public OfferStatus Status { get; set; } = OfferStatus.Draft;
    public string Token { get; set; } = Guid.NewGuid().ToString("N");
    public DateTime? SentAt { get; set; }
    public DateTime? RespondedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public string? Benefits { get; set; }
    public string? Notes { get; set; }
}
