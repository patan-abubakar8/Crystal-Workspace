using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/assets")]
public sealed class AssetsController(IUnitOfService services) : ControllerBase
{
    //categories

    [HttpGet("categories")]
    [RequirePermission(PermissionCatalog.AssetsView)]
    public async Task<IActionResult> GetCategories(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<AssetCategoryDto>>.Ok(await services.Assets.GetCategoriesAsync(ct)));

    [HttpGet("categories/{id:guid}")]
    [RequirePermission(PermissionCatalog.AssetsView)]
    public async Task<IActionResult> GetCategory(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<AssetCategoryDto>.Ok(await services.Assets.GetCategoryAsync(id, ct)));

    [HttpPost("categories")]
    [RequirePermission(PermissionCatalog.AssetsManage)]
    public async Task<IActionResult> CreateCategory(CreateAssetCategoryRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AssetCategoryDto>.Ok(await services.Assets.CreateCategoryAsync(request, ct), "Category created"));

    [HttpPut("categories/{id:guid}")]
    [RequirePermission(PermissionCatalog.AssetsManage)]
    public async Task<IActionResult> UpdateCategory(Guid id, UpdateAssetCategoryRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AssetCategoryDto>.Ok(await services.Assets.UpdateCategoryAsync(id, request, ct), "Category updated"));

    [HttpDelete("categories/{id:guid}")]
    [RequirePermission(PermissionCatalog.AssetsManage)]
    public async Task<IActionResult> DeleteCategory(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Assets.DeleteCategoryAsync(id, ct)));

    // ------------------------------------------------------------ inventory

    [HttpGet]
    [RequirePermission(PermissionCatalog.AssetsView)]
    public async Task<IActionResult> GetPaged([FromQuery] AssetQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<AssetDto>>.Ok(await services.Assets.GetPagedAsync(query, ct)));

    [HttpGet("mine")]
    [RequirePermission(PermissionCatalog.AssetsView)]
    public async Task<IActionResult> GetMine([FromQuery] Guid? employeeId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<AssetDto>>.Ok(await services.Assets.GetMyAssetsAsync(employeeId, ct)));

    [HttpGet("{id:guid}")]
    [RequirePermission(PermissionCatalog.AssetsView)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<AssetDto>.Ok(await services.Assets.GetAsync(id, ct)));

    [HttpPost]
    [RequirePermission(PermissionCatalog.AssetsManage)]
    public async Task<IActionResult> Create(CreateAssetRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AssetDto>.Ok(await services.Assets.CreateAsync(request, ct), "Asset created"));

    [HttpPut("{id:guid}")]
    [RequirePermission(PermissionCatalog.AssetsManage)]
    public async Task<IActionResult> Update(Guid id, UpdateAssetRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AssetDto>.Ok(await services.Assets.UpdateAsync(id, request, ct), "Asset updated"));

    [HttpDelete("{id:guid}")]
    [RequirePermission(PermissionCatalog.AssetsManage)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Assets.DeleteAsync(id, ct)));

    [HttpPost("{id:guid}/assign")]
    [RequirePermission(PermissionCatalog.AssetsManage)]
    public async Task<IActionResult> Assign(Guid id, AssignAssetRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AssetDto>.Ok(await services.Assets.AssignAsync(id, request, ct), "Asset assigned"));

    [HttpPost("{id:guid}/return")]
    [RequirePermission(PermissionCatalog.AssetsManage)]
    public async Task<IActionResult> Return(Guid id, ReturnAssetRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AssetDto>.Ok(await services.Assets.ReturnAsync(id, request, ct), "Asset returned"));

    // ------------------------------------------------------------ requests

    [HttpGet("requests")]
    [RequirePermission(PermissionCatalog.AssetsView)]
    public async Task<IActionResult> GetRequests(
        [FromQuery] PageQuery query, [FromQuery] AssetRequestStatus? status, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<AssetRequestDto>>.Ok(
            await services.Assets.GetRequestsAsync(query, status, ct)));

    [HttpGet("requests/mine")]
    [RequirePermission(PermissionCatalog.AssetsView)]
    public async Task<IActionResult> GetMyRequests([FromQuery] Guid? employeeId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<AssetRequestDto>>.Ok(
            await services.Assets.GetMyRequestsAsync(employeeId, ct)));

    [HttpPost("requests")]
    [RequirePermission(PermissionCatalog.AssetsView)]
    public async Task<IActionResult> CreateRequest(
        CreateAssetRequestRequest request, [FromQuery] Guid? employeeId, CancellationToken ct) =>
        Ok(ApiResponse<AssetRequestDto>.Ok(
            await services.Assets.CreateRequestAsync(request, employeeId, ct), "Request submitted"));

    [HttpPut("requests/{id:guid}/review")]
    [RequirePermission(PermissionCatalog.AssetsApprove)]
    public async Task<IActionResult> ReviewRequest(
        Guid id, ReviewAssetRequestRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AssetRequestDto>.Ok(await services.Assets.ReviewRequestAsync(id, request, ct)));

    [HttpPut("requests/{id:guid}/fulfill")]
    [RequirePermission(PermissionCatalog.AssetsManage)]
    public async Task<IActionResult> FulfillRequest(
        Guid id, FulfillAssetRequestRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AssetRequestDto>.Ok(
            await services.Assets.FulfillRequestAsync(id, request, ct), "Request fulfilled"));
}
