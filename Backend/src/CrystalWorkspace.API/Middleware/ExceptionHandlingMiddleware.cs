using System.Text.Json;
using CrystalWorkspace.Application.Common;
using CrystalWorkspace.Domain.Exceptions;

namespace CrystalWorkspace.API.Middleware;

/// <summary>
/// Global exception handling middleware returning standardized JSON error responses.
/// </summary>
public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger,
    IHostEnvironment environment)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (DomainException ex)
        {
            logger.LogWarning(ex, "Domain exception on {Method} {Path}: {Message}",
                context.Request.Method, context.Request.Path, ex.Message);

            var errors = ex is BusinessValidationException validationEx ? validationEx.Errors : null;
            await WriteErrorAsync(context, ex.StatusCode, ex.Message, errors);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception on {Method} {Path} (TraceId: {TraceId})",
                context.Request.Method, context.Request.Path, context.TraceIdentifier);

            var message = environment.IsDevelopment()
                ? ex.Message
                : "An unexpected error occurred. Please try again later.";

            await WriteErrorAsync(context, StatusCodes.Status500InternalServerError, message, null);
        }
    }

    private static async Task WriteErrorAsync(
        HttpContext context,
        int statusCode,
        string message,
        IDictionary<string, string[]>? errors)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var payload = ApiResponse<object>.Fail(message, errors);
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, JsonOptions));
    }
}
