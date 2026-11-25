using CrystalWorkspace.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrystalWorkspace.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Plans.AnyAsync(cancellationToken))
            return;

        var plans = new List<Plan>
        {
            new()
            {
                Name = "Starter",
                Slug = "starter",
                PriceMonthly = 29,
                PriceYearly = 290,
                MaxUsers = 10,
                MaxStorageGb = 10,
                Features =
                [
                    "Up to 10 employees",
                    "Employee Management",
                    "Leave Management",
                    "Attendance Tracking",
                    "Basic Reports",
                    "Email Support"
                ],
                IsPopular = false,
                IsActive = true,
                DisplayOrder = 1,
                CtaText = "Get Started",
                AccentColor = "#10B981"
            },
            new()
            {
                Name = "Pro",
                Slug = "pro",
                PriceMonthly = 79,
                PriceYearly = 790,
                MaxUsers = 50,
                MaxStorageGb = 50,
                Features =
                [
                    "Up to 50 employees",
                    "Everything in Starter",
                    "Expense Management",
                    "Salary & Payroll",
                    "Project Management",
                    "Recruitment Module",
                    "Custom Roles & RBAC",
                    "Priority Support"
                ],
                IsPopular = true,
                IsActive = true,
                DisplayOrder = 2,
                CtaText = "Start Free Trial",
                AccentColor = "#059669"
            },
            new()
            {
                Name = "Enterprise",
                Slug = "enterprise",
                PriceMonthly = 199,
                PriceYearly = 1990,
                MaxUsers = null,
                MaxStorageGb = 500,
                Features =
                [
                    "Unlimited employees",
                    "Everything in Pro",
                    "Custom Subdomain",
                    "Dedicated Database",
                    "Advanced Analytics",
                    "API Access",
                    "SLA Guarantee",
                    "Dedicated Account Manager"
                ],
                IsPopular = false,
                IsActive = true,
                DisplayOrder = 3,
                CtaText = "Contact Sales",
                AccentColor = "#06B6D4"
            }
        };

        await context.Plans.AddRangeAsync(plans, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}
