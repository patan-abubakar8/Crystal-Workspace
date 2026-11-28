using System.Security.Claims;
using CrystalSpace.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CrystalSpace.Api.Filters;

/// <summary>
/// Requires the caller to hold a permission key. Platform administrators bypass
/// the check; every other caller must carry the matching <c>permission</c> claim.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequirePermissionAttribute(string permission) : Attribute, IAuthorizationFilter
{
    public string Permission { get; } = permission;

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        if (user.Identity?.IsAuthenticated != true)
        {
            context.Result = new UnauthorizedObjectResult(
                ApiResponse<object>.Fail("Authentication is required"));
            return;
        }

        var isPlatformAdmin = string.Equals(
            user.FindFirstValue("platform_admin"), "true", StringComparison.OrdinalIgnoreCase);

        if (isPlatformAdmin)
            return;

        var granted = user.FindAll("permission")
            .Any(claim => string.Equals(claim.Value, Permission, StringComparison.OrdinalIgnoreCase));

        if (granted)
            return;

        context.Result = new ObjectResult(
            ApiResponse<object>.Fail($"Missing permission '{Permission}'"))
        {
            StatusCode = StatusCodes.Status403Forbidden
        };
    }
}
