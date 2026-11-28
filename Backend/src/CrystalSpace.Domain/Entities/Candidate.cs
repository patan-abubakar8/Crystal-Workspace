using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class Candidate : TenantEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? ResumeUrl { get; set; }
    public string? LinkedInUrl { get; set; }
    public string Source { get; set; } = "Careers Page";
    public string? CurrentCompany { get; set; }
    public double ExperienceYears { get; set; }
    public decimal? CurrentCtc { get; set; }
    public decimal? ExpectedCtc { get; set; }
    public string? Notes { get; set; }
    public string FullName => $"{FirstName} {LastName}".Trim();
}
