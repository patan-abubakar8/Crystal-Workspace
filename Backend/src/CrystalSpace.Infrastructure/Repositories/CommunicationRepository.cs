using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Infrastructure.Persistence;

namespace CrystalSpace.Infrastructure.Repositories;

/// <summary>Communication module: announcements, notifications and customers.</summary>
public sealed class CommunicationRepository(ApplicationDbContext context)
    : Repository<Announcement>(context), ICommunicationRepository
{
    public IRepository<Notification> Notifications { get; } = new Repository<Notification>(context);
    public IRepository<Customer> Customers { get; } = new Repository<Customer>(context);
}
