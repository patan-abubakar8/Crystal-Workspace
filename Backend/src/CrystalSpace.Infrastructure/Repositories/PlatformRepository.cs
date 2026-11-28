using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Infrastructure.Repositories;

/// <summary>Platform module: tenants, plans, subscriptions, payments, onboarding and support.</summary>
public sealed class PlatformRepository(ApplicationDbContext context)
    : Repository<Tenant>(context), IPlatformRepository
{
    public IRepository<Plan> Plans { get; } = new Repository<Plan>(context);
    public IRepository<Subscription> Subscriptions { get; } = new Repository<Subscription>(context);
    public IRepository<Payment> Payments { get; } = new Repository<Payment>(context);
    public IRepository<OnboardingRequest> OnboardingRequests { get; } = new Repository<OnboardingRequest>(context);
    public IRepository<SupportTicket> SupportTickets { get; } = new Repository<SupportTicket>(context);
    public IRepository<TicketMessage> TicketMessages { get; } = new Repository<TicketMessage>(context);

    public Task<Tenant?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var normalized = slug.Trim().ToLowerInvariant();

        return Context.Tenants.FirstOrDefaultAsync(t => t.Slug.ToLower() == normalized, cancellationToken);
    }

    public Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default)
    {
        var normalized = slug.Trim().ToLowerInvariant();

        return Context.Tenants.AnyAsync(t => t.Slug.ToLower() == normalized, cancellationToken);
    }
}
