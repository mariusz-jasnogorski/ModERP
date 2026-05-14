using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using ModERP.Shared.Exceptions;
using ValidationException = ModERP.Shared.Exceptions.ValidationException;

namespace ModERP.Api.Filters;

public sealed class FluentValidationActionFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        foreach (var argument in context.ActionArguments.Values.Where(x => x is not null))
        {
            var argumentType = argument!.GetType();
            var validatorType = typeof(IValidator<>).MakeGenericType(argumentType);

            if (context.HttpContext.RequestServices.GetService(validatorType) is not IValidator validator)
                continue;

            var validationContext = new ValidationContext<object>(argument);
            var result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);

            foreach (var group in result.Errors.GroupBy(x => x.PropertyName))
            {
                errors[group.Key] = group.Select(x => x.ErrorMessage).Distinct().ToArray();
            }
        }

        if (errors.Count > 0)
            throw new ValidationException(errors);

        await next();
    }
}
