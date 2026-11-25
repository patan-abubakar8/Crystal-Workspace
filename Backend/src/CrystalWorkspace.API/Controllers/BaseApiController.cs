using CrystalWorkspace.Application.Common;
using CrystalWorkspace.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CrystalWorkspace.API.Controllers;

[ApiController]
[Produces("application/json")]
public abstract class BaseApiController(IUnitOfService unitOfService) : ControllerBase
{
    protected IUnitOfService Services { get; } = unitOfService;

    protected ActionResult<ApiResponse<T>> OkResponse<T>(T data, string? message = null) =>
        Ok(ApiResponse<T>.Ok(data, message));

    protected ActionResult<ApiResponse<T>> CreatedResponse<T>(
        string actionName,
        object routeValues,
        T data,
        string? message = null) =>
        CreatedAtAction(actionName, routeValues, ApiResponse<T>.Ok(data, message));
}
