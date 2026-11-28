using CrystalSpace.Application.Common;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CrystalSpace.Api.Filters;

/// <summary>
/// Validates every action argument that has a registered validator and short
/// circuits the request with a 422 envelope listing the failures.
/// </summary>
public sealed class ValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null)
                continue;

            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (context.HttpContext.RequestServices.GetService(validatorType) is not IValidator validator)
                continue;

            var validationContext = new ValidationContext<object>(argument);
            ValidationResult result = await validator.ValidateAsync(
                validationContext, context.HttpContext.RequestAborted);

            if (result.IsValid)
                continue;

            var errors = result.Errors
                .GroupBy(failure => ToCamelCase(failure.PropertyName))
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(failure => failure.ErrorMessage).ToArray());

            throw new AppValidationException(errors);
        }

        await next();
    }

    private static string ToCamelCase(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "request";

        var segments = value.Split('.');
        return string.Join('.', segments.Select(segment =>
            char.ToLowerInvariant(segment[0]) + segment[1..]));
    }
}
