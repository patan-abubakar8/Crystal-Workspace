using CrystalWorkspace.Application;
using CrystalWorkspace.Application.DTOs;
using CrystalWorkspace.Application.Interfaces;
using CrystalWorkspace.Domain.Enums;
using CrystalWorkspace.Domain.Exceptions;
using CrystalWorkspace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CrystalWorkspace.Tests;

public sealed class UnitOfServiceTests : IDisposable
{
    private readonly ServiceProvider _provider;
    private readonly AppDbContext _dbContext;
    private readonly IUnitOfService _services;

    public UnitOfServiceTests()
    {
        var services = new ServiceCollection();
        var dbName = $"TestDb_{Guid.NewGuid():N}";

        services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase(dbName));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddApplication();

        _provider = services.BuildServiceProvider();
        _dbContext = _provider.GetRequiredService<AppDbContext>();
        _services = _provider.GetRequiredService<IUnitOfService>();
    }

    [Fact]
    public async Task Seeder_And_PlanService_ReturnsActiveOrderedPlans()
    {
        await DatabaseSeeder.SeedAsync(_dbContext);

        var plans = await _services.Plans.GetActivePlansAsync();

        Assert.Equal(3, plans.Count);
        Assert.Equal(["Starter", "Pro", "Enterprise"], plans.Select(p => p.Name).ToArray());
    }

    [Fact]
    public async Task PlanService_CreateAndSoftDelete_WorksCorrectly()
    {
        var created = await _services.Plans.CreateAsync(new CreatePlanRequest(
            Name: "Custom",
            Slug: "Custom",
            PriceMonthly: 299,
            PriceYearly: 2990,
            MaxUsers: 200,
            MaxStorageGb: 1000,
            Features: ["Dedicated Support"]));

        Assert.Equal("custom", created.Slug);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _services.Plans.CreateAsync(new CreatePlanRequest(
                Name: "Duplicate",
                Slug: "custom",
                PriceMonthly: 10,
                PriceYearly: 100,
                MaxUsers: 5,
                MaxStorageGb: 5,
                Features: [])));

        await _services.Plans.DeleteAsync(created.Id);
        await Assert.ThrowsAsync<NotFoundException>(() => _services.Plans.GetByIdAsync(created.Id));
    }

    [Fact]
    public async Task TenantService_CreateAndUpdateStatus_WorksThroughUnitOfService()
    {
        await DatabaseSeeder.SeedAsync(_dbContext);
        var starter = (await _services.Plans.GetActivePlansAsync()).First();

        var tenant = await _services.Tenants.CreateAsync(new CreateTenantRequest(
            CompanyName: "Acme Corp",
            Slug: "acme-corp",
            PlanId: starter.Id,
            OwnerEmail: "owner@acme.com",
            OwnerName: "Jane Doe"));

        Assert.Equal("tenant_acme_corp", tenant.DbName);
        Assert.Equal(TenantStatus.Trial, tenant.Status);
        Assert.Equal(starter.Name, tenant.PlanName);

        var updated = await _services.Tenants.UpdateStatusAsync(
            tenant.Id,
            new UpdateTenantStatusRequest(TenantStatus.Active));

        Assert.Equal(TenantStatus.Active, updated.Status);
    }

    [Fact]
    public async Task OnboardingService_SubmitAndTransitionStatus_Works()
    {
        var submitted = await _services.Onboarding.SubmitAsync(new CreateOnboardingRequest(
            CompanyName: "Globex",
            ContactName: "Hank Scorpio",
            Email: "hank@globex.com",
            EmployeeCount: 150,
            RequestedPlanSlug: "enterprise"));

        Assert.Equal(OnboardingStatus.Pending, submitted.Status);

        var contacted = await _services.Onboarding.UpdateStatusAsync(
            submitted.Id,
            new UpdateOnboardingStatusRequest(OnboardingStatus.Contacted));

        Assert.Equal(OnboardingStatus.Contacted, contacted.Status);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _provider.Dispose();
    }
}
