using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

/// <summary>
/// Exposes the authenticated caller's own effective permissions so the client can
/// render navigation and page actions without hardcoding role rules.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/permissions")]
public sealed class PermissionsController(ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("my")]
    public IActionResult GetMine() =>
        Ok(ApiResponse<IReadOnlyDictionary<string, PagePermissionDto>>.Ok(
            PermissionMap.Build(currentUser.Permissions, currentUser.IsPlatformAdmin)));
}
