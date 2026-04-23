using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PersonDirectory.Core.UseCase.Ports.Driven.Localization;

namespace PersonDirectory.EntryPoint.Filters;

public sealed class ValidateModelAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext ctx)
    {
        if (ctx.ModelState.IsValid) return;

        var localizer = (ILocalizer)ctx.HttpContext.RequestServices.GetService(typeof(ILocalizer))!;

        var errors = ctx.ModelState
            .Where(kv => kv.Value!.Errors.Count > 0)
            .ToDictionary(
                kv => kv.Key,
                kv => kv.Value!.Errors.Select(e =>
                        string.IsNullOrEmpty(e.ErrorMessage) ? "Validation.Failed" : e.ErrorMessage)
                    .Select(msg => localizer[msg])
                    .ToArray());

        ctx.Result = new BadRequestObjectResult(new
        {
            message = localizer["Validation.Failed"],
            errors
        });
    }
}