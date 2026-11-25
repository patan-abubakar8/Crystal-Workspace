using System.Text.Json;
using CrystalWorkspace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrystalWorkspace.Infrastructure.Persistence.Configurations;

public sealed class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.ToTable("plans");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Slug).HasMaxLength(100).IsRequired();
        builder.HasIndex(p => p.Slug).IsUnique();

        builder.Property(p => p.PriceMonthly).HasPrecision(10, 2);
        builder.Property(p => p.PriceYearly).HasPrecision(10, 2);
        builder.Property(p => p.CtaText).HasMaxLength(50);
        builder.Property(p => p.AccentColor).HasMaxLength(20);

        builder.Property(p => p.Features)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>(),
                new ValueComparer<List<string>>(
                    (c1, c2) => c1 != null && c2 != null && c1.SequenceEqual(c2),
                    c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    c => c.ToList()));

        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}

public sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("tenants");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.CompanyName).HasMaxLength(255).IsRequired();
        builder.Property(t => t.Slug).HasMaxLength(100).IsRequired();
        builder.HasIndex(t => t.Slug).IsUnique();

        builder.Property(t => t.DbName).HasMaxLength(100).IsRequired();
        builder.HasIndex(t => t.DbName).IsUnique();

        builder.Property(t => t.CustomDomain).HasMaxLength(255);
        builder.Property(t => t.DbHost).HasMaxLength(255);
        builder.Property(t => t.OwnerEmail).HasMaxLength(255).IsRequired();
        builder.Property(t => t.OwnerName).HasMaxLength(255).IsRequired();

        builder.HasOne(t => t.Plan)
            .WithMany(p => p.Tenants)
            .HasForeignKey(t => t.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(t => !t.IsDeleted);
    }
}

public sealed class OnboardingRequestConfiguration : IEntityTypeConfiguration<OnboardingRequest>
{
    public void Configure(EntityTypeBuilder<OnboardingRequest> builder)
    {
        builder.ToTable("onboarding_requests");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.CompanyName).HasMaxLength(255).IsRequired();
        builder.Property(r => r.ContactName).HasMaxLength(255).IsRequired();
        builder.Property(r => r.Email).HasMaxLength(255).IsRequired();
        builder.Property(r => r.Phone).HasMaxLength(50);
        builder.Property(r => r.Message).HasMaxLength(2000);
        builder.Property(r => r.RequestedPlanSlug).HasMaxLength(100);

        builder.HasIndex(r => r.Email);
        builder.HasQueryFilter(r => !r.IsDeleted);
    }
}
