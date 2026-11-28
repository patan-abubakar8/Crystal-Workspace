using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/users")]
public sealed class UsersController(IUnitOfService services) : ControllerBase
{
    // ------------------------------------------------------------ users

    [HttpGet]
    [RequirePermission(PermissionCatalog.UsersView)]
    public async Task<IActionResult> GetPaged([FromQuery] UserQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<UserDto>>.Ok(await services.Users.GetPagedAsync(query, ct)));

    [HttpGet("{id:guid}")]
    [RequirePermission(PermissionCatalog.UsersView)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<UserDto>.Ok(await services.Users.GetAsync(id, ct)));

    [HttpPost]
    [RequirePermission(PermissionCatalog.UsersManage)]
    public async Task<IActionResult> Create(CreateUserRequest request, CancellationToken ct) =>
        Ok(ApiResponse<UserDto>.Ok(await services.Users.CreateAsync(request, ct), "User created"));

    [HttpPut("{id:guid}")]
    [RequirePermission(PermissionCatalog.UsersManage)]
    public async Task<IActionResult> Update(Guid id, UpdateUserRequest request, CancellationToken ct) =>
        Ok(ApiResponse<UserDto>.Ok(await services.Users.UpdateAsync(id, request, ct), "User updated"));

    [HttpPatch("{id:guid}/status")]
    [RequirePermission(PermissionCatalog.UsersManage)]
    public async Task<IActionResult> SetStatus(Guid id, SetUserStatusRequest request, CancellationToken ct) =>
        Ok(ApiResponse<UserDto>.Ok(await services.Users.SetStatusAsync(id, request.IsActive, ct)));

    [HttpPut("{id:guid}/role")]
    [RequirePermission(PermissionCatalog.UsersManage)]
    public async Task<IActionResult> SetRole(Guid id, SetUserRoleRequest request, CancellationToken ct) =>
        Ok(ApiResponse<UserDto>.Ok(await services.Users.SetRoleAsync(id, request.RoleId, ct)));

    [HttpDelete("{id:guid}")]
    [RequirePermission(PermissionCatalog.UsersManage)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Users.DeleteAsync(id, ct)));

    // ------------------------------------------------------------ roles

    [HttpGet("roles")]
    [RequirePermission(PermissionCatalog.RolesView)]
    public async Task<IActionResult> GetRoles(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<RoleDto>>.Ok(await services.Users.GetRolesAsync(ct)));

    [HttpPost("roles")]
    [RequirePermission(PermissionCatalog.RolesManage)]
    public async Task<IActionResult> CreateRole(CreateRoleRequest request, CancellationToken ct) =>
        Ok(ApiResponse<RoleDto>.Ok(await services.Users.CreateRoleAsync(request, ct), "Role created"));

    [HttpPut("roles/{id:guid}")]
    [RequirePermission(PermissionCatalog.RolesManage)]
    public async Task<IActionResult> UpdateRole(Guid id, UpdateRoleRequest request, CancellationToken ct) =>
        Ok(ApiResponse<RoleDto>.Ok(await services.Users.UpdateRoleAsync(id, request, ct), "Role updated"));

    [HttpPut("roles/{id:guid}/permissions")]
    [RequirePermission(PermissionCatalog.RolesManage)]
    public async Task<IActionResult> SetRolePermissions(Guid id, SetRolePermissionsRequest request, CancellationToken ct) =>
        Ok(ApiResponse<RoleDto>.Ok(await services.Users.SetRolePermissionsAsync(id, request.Permissions, ct)));

    [HttpDelete("roles/{id:guid}")]
    [RequirePermission(PermissionCatalog.RolesManage)]
    public async Task<IActionResult> DeleteRole(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Users.DeleteRoleAsync(id, ct)));

    [HttpGet("permissions")]
    [RequirePermission(PermissionCatalog.RolesView)]
    public async Task<IActionResult> GetPermissions(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<PermissionDto>>.Ok(await services.Users.GetPermissionsAsync(ct)));
}
