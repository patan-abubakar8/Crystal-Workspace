using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces;
using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Application.Mappings;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Application.Services;

public sealed class AssetService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : IAssetService
{
    // ------------------------------------------------------------ categories

    public async Task<IReadOnlyList<AssetCategoryDto>> GetCategoriesAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var categories = await unitOfWork.Assets.Categories.Query()
            .Where(c => c.TenantId == tenantId)
            .OrderBy(c => c.Name)
            .ToListAsync(ct);

        var counts = await unitOfWork.Assets.Query()
            .Where(a => a.TenantId == tenantId)
            .GroupBy(a => a.CategoryId)
            .Select(g => new { CategoryId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.CategoryId, x => x.Count, ct);

        return categories.Select(c => c.ToDto(counts.GetValueOrDefault(c.Id))).ToList();
    }

    public async Task<AssetCategoryDto> GetCategoryAsync(Guid id, CancellationToken ct = default)
    {
        var category = await FindCategoryAsync(id, ct);
        var count = await unitOfWork.Assets.CountAsync(
            a => a.TenantId == category.TenantId && a.CategoryId == id, ct);

        return category.ToDto(count);
    }

    public async Task<AssetCategoryDto> CreateCategoryAsync(CreateAssetCategoryRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var name = request.Name.Trim();

        if (await unitOfWork.Assets.Categories.ExistsAsync(
                c => c.TenantId == tenantId && c.Name.ToLower() == name.ToLower(), ct))
            throw new ConflictException($"An asset category named '{name}' already exists");

        var category = new AssetCategory
        {
            TenantId = tenantId,
            Name = name,
            Description = request.Description,
            DepreciationRate = request.DepreciationRate,
            IsActive = true
        };

        await unitOfWork.Assets.Categories.AddAsync(category, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return category.ToDto(0);
    }

    public async Task<AssetCategoryDto> UpdateCategoryAsync(Guid id, UpdateAssetCategoryRequest request, CancellationToken ct = default)
    {
        var category = await FindCategoryAsync(id, ct, tracked: true);
        var name = request.Name.Trim();

        if (await unitOfWork.Assets.Categories.ExistsAsync(
                c => c.TenantId == category.TenantId && c.Name.ToLower() == name.ToLower() && c.Id != id, ct))
            throw new ConflictException($"An asset category named '{name}' already exists");

        category.Name = name;
        category.Description = request.Description;
        category.DepreciationRate = request.DepreciationRate;
        category.IsActive = request.IsActive;
        category.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetCategoryAsync(id, ct);
    }

    public async Task<OperationResult> DeleteCategoryAsync(Guid id, CancellationToken ct = default)
    {
        var category = await FindCategoryAsync(id, ct, tracked: true);

        if (await unitOfWork.Assets.ExistsAsync(a => a.TenantId == category.TenantId && a.CategoryId == id, ct))
            throw new BusinessRuleException("Assets still reference this category; deactivate it instead");

        unitOfWork.Assets.Categories.Remove(category);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Asset category deleted");
    }

    // ------------------------------------------------------------ assets

    public async Task<PagedResult<AssetDto>> GetPagedAsync(AssetQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var assets = unitOfWork.Assets.Query()
            .Where(a => a.TenantId == tenantId)
            .Include(a => a.Category)
            .AsQueryable();

        if (query.CategoryId is { } categoryId)
            assets = assets.Where(a => a.CategoryId == categoryId);

        if (query.Status is { } status)
            assets = assets.Where(a => a.Status == status);

        if (query.AssignedToEmployeeId is { } assignedTo)
            assets = assets.Where(a => a.AssignedToEmployeeId == assignedTo);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            assets = assets.Where(a =>
                a.Name.ToLower().Contains(term) ||
                a.AssetTag.ToLower().Contains(term) ||
                (a.SerialNumber ?? string.Empty).ToLower().Contains(term));
        }

        var paged = await assets
            .OrderBy(a => a.AssetTag)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        var names = await AssigneeNamesAsync(paged.Items.Select(a => a.AssignedToEmployeeId), ct);

        return new PagedResult<AssetDto>(
            paged.Items.Select(a => MapAsset(a, names)).ToList(),
            paged.Page, paged.PageSize, paged.TotalCount);
    }

    public async Task<AssetDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var asset = await FindAssetAsync(id, ct);
        var names = await AssigneeNamesAsync([asset.AssignedToEmployeeId], ct);
        return MapAsset(asset, names);
    }

    public async Task<AssetDto> CreateAsync(CreateAssetRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var tag = request.AssetTag.Trim();

        if (await unitOfWork.Assets.ExistsAsync(a => a.TenantId == tenantId && a.AssetTag.ToLower() == tag.ToLower(), ct))
            throw new ConflictException($"An asset with tag '{tag}' already exists");

        await FindCategoryAsync(request.CategoryId, ct);

        var asset = new Asset
        {
            TenantId = tenantId,
            AssetTag = tag,
            Name = request.Name.Trim(),
            CategoryId = request.CategoryId,
            Manufacturer = request.Manufacturer,
            Model = request.Model,
            SerialNumber = request.SerialNumber,
            PurchaseDate = request.PurchaseDate,
            PurchaseCost = request.PurchaseCost,
            Condition = string.IsNullOrWhiteSpace(request.Condition) ? "New" : request.Condition.Trim(),
            Status = AssetStatus.Available,
            Location = request.Location,
            Notes = request.Notes
        };

        await unitOfWork.Assets.AddAsync(asset, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await GetAsync(asset.Id, ct);
    }

    public async Task<AssetDto> UpdateAsync(Guid id, UpdateAssetRequest request, CancellationToken ct = default)
    {
        var asset = await FindAssetAsync(id, ct, tracked: true);
        await FindCategoryAsync(request.CategoryId, ct);

        asset.Name = request.Name.Trim();
        asset.CategoryId = request.CategoryId;
        asset.Manufacturer = request.Manufacturer;
        asset.Model = request.Model;
        asset.SerialNumber = request.SerialNumber;
        asset.PurchaseDate = request.PurchaseDate;
        asset.PurchaseCost = request.PurchaseCost;
        asset.Condition = string.IsNullOrWhiteSpace(request.Condition) ? asset.Condition : request.Condition.Trim();
        asset.Status = request.Status;
        asset.Location = request.Location;
        asset.Notes = request.Notes;
        asset.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<OperationResult> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var asset = await FindAssetAsync(id, ct, tracked: true);

        if (asset.Status == AssetStatus.Assigned)
            throw new BusinessRuleException("Return this asset before deleting it");

        unitOfWork.Assets.Remove(asset);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Asset deleted");
    }

    public async Task<AssetDto> AssignAsync(Guid id, AssignAssetRequest request, CancellationToken ct = default)
    {
        var asset = await FindAssetAsync(id, ct, tracked: true);

        if (asset.Status == AssetStatus.Assigned)
            throw new ConflictException("This asset is already assigned; return it first");

        if (asset.Status is AssetStatus.Retired or AssetStatus.Lost)
            throw new BusinessRuleException("Retired or lost assets cannot be assigned");

        if (!await unitOfWork.Organization.ExistsAsync(
                e => e.Id == request.EmployeeId && e.TenantId == asset.TenantId, ct))
            throw new NotFoundException("Employee not found");

        await unitOfWork.Assets.Assignments.AddAsync(new AssetAssignment
        {
            TenantId = asset.TenantId,
            AssetId = asset.Id,
            EmployeeId = request.EmployeeId,
            AssignedAt = clock.UtcNow,
            ConditionOnAssign = string.IsNullOrWhiteSpace(request.ConditionOnAssign) ? "Good" : request.ConditionOnAssign.Trim(),
            Notes = request.Notes
        }, ct);

        asset.AssignedToEmployeeId = request.EmployeeId;
        asset.AssignedAt = clock.UtcNow;
        asset.Status = AssetStatus.Assigned;
        asset.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<AssetDto> ReturnAsync(Guid id, ReturnAssetRequest request, CancellationToken ct = default)
    {
        var asset = await FindAssetAsync(id, ct, tracked: true);

        if (asset.Status != AssetStatus.Assigned)
            throw new BusinessRuleException("This asset is not currently assigned");

        var assignment = await unitOfWork.Assets.Assignments.Query(false)
            .Where(a => a.TenantId == asset.TenantId && a.AssetId == asset.Id && a.ReturnedAt == null)
            .OrderByDescending(a => a.AssignedAt)
            .FirstOrDefaultAsync(ct);

        if (assignment is not null)
        {
            assignment.ReturnedAt = clock.UtcNow;
            assignment.ConditionOnReturn = request.ConditionOnReturn;
            assignment.Notes = request.Notes ?? assignment.Notes;
            assignment.UpdatedAt = clock.UtcNow;
        }

        asset.AssignedToEmployeeId = null;
        asset.AssignedAt = null;
        asset.Status = AssetStatus.Available;
        asset.Condition = string.IsNullOrWhiteSpace(request.ConditionOnReturn) ? asset.Condition : request.ConditionOnReturn.Trim();
        asset.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<IReadOnlyList<AssetDto>> GetMyAssetsAsync(Guid? employeeId, CancellationToken ct = default)
    {
        var resolvedEmployeeId = await unitOfWork.ResolveEmployeeAsync(currentUser, employeeId, ct);

        var assets = await unitOfWork.Assets.Query()
            .Where(a => a.AssignedToEmployeeId == resolvedEmployeeId)
            .Include(a => a.Category)
            .OrderBy(a => a.AssetTag)
            .ToListAsync(ct);

        var names = await AssigneeNamesAsync([resolvedEmployeeId], ct);
        return assets.Select(a => MapAsset(a, names)).ToList();
    }

    // ------------------------------------------------------------ asset requests

    public async Task<PagedResult<AssetRequestDto>> GetRequestsAsync(
        PageQuery query, AssetRequestStatus? status, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var requests = unitOfWork.Assets.Requests.Query()
            .Where(r => r.TenantId == tenantId)
            .Include(r => r.Employee)
            .Include(r => r.AssetCategory)
            .AsQueryable();

        if (status is { } statusFilter)
            requests = requests.Where(r => r.Status == statusFilter);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            requests = requests.Where(r => r.Justification.ToLower().Contains(term));
        }

        var paged = await requests
            .OrderByDescending(r => r.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return paged.Map(r => r.ToDto());
    }

    public async Task<IReadOnlyList<AssetRequestDto>> GetMyRequestsAsync(Guid? employeeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var resolvedEmployeeId = await unitOfWork.ResolveEmployeeAsync(currentUser, employeeId, ct);

        var requests = await unitOfWork.Assets.Requests.Query()
            .Where(r => r.TenantId == tenantId && r.EmployeeId == resolvedEmployeeId)
            .Include(r => r.Employee)
            .Include(r => r.AssetCategory)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);

        return requests.Select(r => r.ToDto()).ToList();
    }

    public async Task<AssetRequestDto> CreateRequestAsync(
        CreateAssetRequestRequest request, Guid? employeeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var resolvedEmployeeId = await unitOfWork.ResolveEmployeeAsync(currentUser, employeeId, ct);

        var category = await FindCategoryAsync(request.AssetCategoryId, ct);

        var assetRequest = new AssetRequest
        {
            TenantId = tenantId,
            EmployeeId = resolvedEmployeeId,
            AssetCategoryId = category.Id,
            AssetId = request.AssetId,
            Justification = request.Justification.Trim(),
            Status = AssetRequestStatus.Pending
        };

        await unitOfWork.Assets.Requests.AddAsync(assetRequest, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await MapRequestAsync(tenantId, assetRequest.Id, ct);
    }

    public async Task<AssetRequestDto> ReviewRequestAsync(
        Guid id, ReviewAssetRequestRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var assetRequest = await FindTrackedRequestAsync(tenantId, id, ct);

        if (assetRequest.Status != AssetRequestStatus.Pending)
            throw new BusinessRuleException("Only pending asset requests can be reviewed");

        var decision = (request.Decision ?? string.Empty).Trim().ToLowerInvariant();
        if (decision is not ("approve" or "approved" or "reject" or "rejected"))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["decision"] = ["Decision must be 'approve' or 'reject'"]
            });

        assetRequest.Status = decision.StartsWith("approve") ? AssetRequestStatus.Approved : AssetRequestStatus.Rejected;
        assetRequest.ReviewComment = request.Comment;
        assetRequest.ReviewedAt = clock.UtcNow;
        assetRequest.ReviewedByUserId = currentUser.UserId;
        assetRequest.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await MapRequestAsync(tenantId, id, ct);
    }

    public async Task<AssetRequestDto> FulfillRequestAsync(
        Guid id, FulfillAssetRequestRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var assetRequest = await FindTrackedRequestAsync(tenantId, id, ct);

        if (assetRequest.Status is AssetRequestStatus.Rejected or AssetRequestStatus.Cancelled or AssetRequestStatus.Fulfilled)
            throw new BusinessRuleException("This request cannot be fulfilled in its current state");

        var asset = await FindAssetAsync(request.AssetId, ct, tracked: true);

        if (asset.Status == AssetStatus.Assigned)
            throw new ConflictException("The selected asset is already assigned");

        await unitOfWork.Assets.Assignments.AddAsync(new AssetAssignment
        {
            TenantId = tenantId,
            AssetId = asset.Id,
            EmployeeId = assetRequest.EmployeeId,
            AssignedAt = clock.UtcNow,
            ConditionOnAssign = "Good",
            Notes = request.Comment
        }, ct);

        asset.AssignedToEmployeeId = assetRequest.EmployeeId;
        asset.AssignedAt = clock.UtcNow;
        asset.Status = AssetStatus.Assigned;
        asset.UpdatedAt = clock.UtcNow;

        assetRequest.Status = AssetRequestStatus.Fulfilled;
        assetRequest.FulfilledAssetId = asset.Id;
        assetRequest.ReviewComment ??= request.Comment;
        assetRequest.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await MapRequestAsync(tenantId, id, ct);
    }

    // ------------------------------------------------------------ helpers

    private static AssetDto MapAsset(Asset asset, IReadOnlyDictionary<Guid, string> names)
    {
        var dto = asset.ToDto();
        return asset.AssignedToEmployeeId is { } assignedTo
            ? dto with { AssignedToName = names.GetValueOrDefault(assignedTo) }
            : dto;
    }

    private async Task<Dictionary<Guid, string>> AssigneeNamesAsync(IEnumerable<Guid?> ids, CancellationToken ct)
    {
        var distinct = ids.Where(id => id.HasValue).Select(id => id!.Value).Distinct().ToList();
        if (distinct.Count == 0)
            return [];

        return await unitOfWork.Organization.Query()
            .Where(e => distinct.Contains(e.Id))
            .Select(e => new { e.Id, e.FirstName, e.LastName })
            .ToDictionaryAsync(e => e.Id, e => (e.FirstName + " " + e.LastName).Trim(), ct);
    }

    private async Task<Asset> FindAssetAsync(Guid id, CancellationToken ct, bool tracked = false)
    {
        var tenantId = currentUser.RequireTenantId();
        var query = tracked ? unitOfWork.Assets.Query(false) : unitOfWork.Assets.Query();

        return await query
            .Include(a => a.Category)
            .FirstOrDefaultAsync(a => a.Id == id && a.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Asset not found");
    }

    private async Task<AssetCategory> FindCategoryAsync(Guid id, CancellationToken ct, bool tracked = false)
    {
        var tenantId = currentUser.RequireTenantId();
        var query = tracked ? unitOfWork.Assets.Categories.Query(false) : unitOfWork.Assets.Categories.Query();

        return await query.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Asset category not found");
    }

    private async Task<AssetRequest> FindTrackedRequestAsync(Guid tenantId, Guid id, CancellationToken ct) =>
        await unitOfWork.Assets.Requests.Query(false)
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId, ct)
        ?? throw new NotFoundException("Asset request not found");

    private async Task<AssetRequestDto> MapRequestAsync(Guid tenantId, Guid id, CancellationToken ct)
    {
        var assetRequest = await unitOfWork.Assets.Requests.Query()
            .Where(r => r.Id == id && r.TenantId == tenantId)
            .Include(r => r.Employee)
            .Include(r => r.AssetCategory)
            .FirstAsync(ct);

        return assetRequest.ToDto();
    }
}
