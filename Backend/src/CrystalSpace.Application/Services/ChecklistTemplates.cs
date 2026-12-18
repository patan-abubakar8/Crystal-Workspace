using CrystalSpace.Domain.Entities;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Application.Services;

/// <summary>
/// Default onboarding and offboarding item sets. Templates live in code so a new
/// workspace can run the process immediately; a checklist copies its items on
/// start, so later template changes never rewrite a running process.
/// </summary>
public static class ChecklistTemplates
{
    public const string OnboardingTemplateName = "Standard onboarding";
    public const string OffboardingTemplateName = "Standard offboarding";

    public static IReadOnlyList<EmployeeChecklistTask> Build(
        ChecklistKind kind, DateOnly start, DateOnly? due)
    {
        var items = kind == ChecklistKind.Onboarding ? OnboardingItems() : OffboardingItems();

        return items
            .Select((item, index) => new EmployeeChecklistTask
            {
                Title = item.Title,
                Description = item.Description,
                Category = item.Category,
                Owner = item.Owner,
                IsRequired = item.IsRequired,
                SortOrder = index,
                DueDate = item.DueAfterDays is { } days ? start.AddDays(days) : due
            })
            .ToList();
    }

    private static IReadOnlyList<TemplateItem> OnboardingItems() =>
    [
        new("Collect signed offer letter and contract", "Store the countersigned documents on the employee record.", "Documents", ChecklistOwner.Hr, 1),
        new("Verify identity and education documents", "Check identity proof, address proof and highest qualification.", "Documents", ChecklistOwner.Hr, 3),
        new("Create workspace account", "Provision the login and assign the base role.", "Access", ChecklistOwner.It, 2),
        new("Issue devices and access cards", "Record asset tags against the employee.", "IT", ChecklistOwner.It, 3),
        new("Add to payroll and set salary structure", "Capture the effective-dated salary revision before the first payroll run.", "Payroll", ChecklistOwner.Finance, 5),
        new("Assign leave policy and initial balances", "Apply the department leave policy and open the balance year.", "Leave", ChecklistOwner.Hr, 5),
        new("Run induction and policy briefing", "Cover code of conduct, security and workplace policies.", "Culture", ChecklistOwner.Hr, 7),
        new("Introduce the team and assign a buddy", "Share the reporting line and first-week schedule.", "Culture", ChecklistOwner.Manager, 5),
        new("Agree 30/60/90 day goals", "Record measurable objectives for the probation period.", "Performance", ChecklistOwner.Manager, 14),
        new("Confirm personal details in the profile", "Review contact, address and emergency contact details.", "Documents", ChecklistOwner.Employee, 7)
    ];

    private static IReadOnlyList<TemplateItem> OffboardingItems() =>
    [
        new("Capture resignation and confirm last working day", "Record the notice period and final date in the employment record.", "Documents", ChecklistOwner.Hr, 0),
        new("Agree the handover plan", "List active projects, owners and transition dates.", "Handover", ChecklistOwner.Manager, 3),
        new("Complete knowledge transfer", "Walk the team through runbooks, accounts and open work.", "Handover", ChecklistOwner.Manager, 10),
        new("Revoke system access", "Disable the workspace login and revoke shared credentials.", "Access", ChecklistOwner.It, 0),
        new("Collect devices and access cards", "Verify condition and record the asset return.", "IT", ChecklistOwner.It, 0),
        new("Recover assigned assets", "Close every open asset assignment.", "IT", ChecklistOwner.Hr, 0),
        new("Conduct the exit interview", "Capture feedback and reasons for leaving.", "Culture", ChecklistOwner.Hr, 1),
        new("Settle final dues and deductions", "Close the final payroll and expense claims.", "Payroll", ChecklistOwner.Finance, 5),
        new("Issue experience and relieving letters", "Add the signed letters to the employee record.", "Documents", ChecklistOwner.Hr, 7),
        new("Complete clearance sign-off", "Confirm every owner has signed off before the record is archived.", "Documents", ChecklistOwner.Hr, 7)
    ];

    private sealed record TemplateItem(
        string Title, string? Description, string Category, ChecklistOwner Owner,
        int? DueAfterDays, bool IsRequired = true);
}
