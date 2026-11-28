using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class EmployeeDraft : TenantEntity
{
    public Guid OwnerUserId { get; set; }
    public int CurrentStep { get; set; } = 1;
    public string DataJson { get; set; } = "{}";
    public EmploymentOnboardingStatus Status { get; set; } = EmploymentOnboardingStatus.Draft;
    public Guid? SubmittedEmployeeId { get; set; }
    public string? ReviewNotes { get; set; }
}
