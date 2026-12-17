using KomfortOtdykh.Services;
using Microsoft.AspNetCore.Mvc.Filters;

namespace KomfortOtdykh.Filters;

public sealed class ApiExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not AppException ex)
            return;
        if (!context.HttpContext.Request.Path.StartsWithSegments("/api"))
            return;

        context.Result = new ObjectResult(new { message = ex.Message }) { StatusCode = ex.Status };
        context.ExceptionHandled = true;
    }
}
