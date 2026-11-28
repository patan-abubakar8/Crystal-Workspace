using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class ReportingRelationship : TenantEntity
{
    public Guid EmployeeId { get; set; }
    public Guid ManagerId { get; set; }
    public string RelationshipType { get; set; } = "Line";
    public bool IsPrimary { get; set; } = true;
}
