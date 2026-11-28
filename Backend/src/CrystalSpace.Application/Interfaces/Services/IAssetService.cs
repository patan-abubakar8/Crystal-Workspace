using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Services;

public interface IAssetService
{
    Task<IReadOnlyList<AssetCategoryDto>> GetCategoriesAsync(CancellationToken ct = default);
    Task<AssetCategoryDto> GetCategoryAsync(Guid id, CancellationToken ct = default);
    Task<AssetCategoryDto> CreateCategoryAsync(CreateAssetCategoryRequest request, CancellationToken ct = default);
    Task<AssetCategoryDto> UpdateCategoryAsync(Guid id, UpdateAssetCategoryRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteCategoryAsync(Guid id, CancellationToken ct = default);

    Task<PagedResult<AssetDto>> GetPagedAsync(AssetQuery query, CancellationToken ct = default);
    Task<AssetDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<AssetDto> CreateAsync(CreateAssetRequest request, CancellationToken ct = default);
    Task<AssetDto> UpdateAsync(Guid id, UpdateAssetRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(Guid id, CancellationToken ct = default);
    Task<AssetDto> AssignAsync(Guid id, AssignAssetRequest request, CancellationToken ct = default);
    Task<AssetDto> ReturnAsync(Guid id, ReturnAssetRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<AssetDto>> GetMyAssetsAsync(Guid? employeeId, CancellationToken ct = default);

    Task<PagedResult<AssetRequestDto>> GetRequestsAsync(PageQuery query, AssetRequestStatus? status, CancellationToken ct = default);
    Task<IReadOnlyList<AssetRequestDto>> GetMyRequestsAsync(Guid? employeeId, CancellationToken ct = default);
    Task<AssetRequestDto> CreateRequestAsync(CreateAssetRequestRequest request, Guid? employeeId, CancellationToken ct = default);
    Task<AssetRequestDto> ReviewRequestAsync(Guid id, ReviewAssetRequestRequest request, CancellationToken ct = default);
    Task<AssetRequestDto> FulfillRequestAsync(Guid id, FulfillAssetRequestRequest request, CancellationToken ct = default);
}
