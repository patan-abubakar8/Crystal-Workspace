using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Infrastructure.Persistence;

namespace CrystalSpace.Infrastructure.Repositories;

/// <summary>Asset module: categories, inventory, assignments and requests.</summary>
public sealed class AssetRepository(ApplicationDbContext context)
    : Repository<Asset>(context), IAssetRepository
{
    public IRepository<AssetCategory> Categories { get; } = new Repository<AssetCategory>(context);
    public IRepository<AssetAssignment> Assignments { get; } = new Repository<AssetAssignment>(context);
    public IRepository<AssetRequest> Requests { get; } = new Repository<AssetRequest>(context);
}
