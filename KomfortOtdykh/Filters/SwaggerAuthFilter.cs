using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace KomfortOtdykh.Filters;

public sealed class SwaggerAuthFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var method = context.MethodInfo;
        var anonymous = method.IsDefined(typeof(AllowAnonymousAttribute), inherit: true);
        var authorized = method.IsDefined(typeof(AuthorizeAttribute), inherit: true)
            || method.DeclaringType?.IsDefined(typeof(AuthorizeAttribute), inherit: true) == true;

        if (!authorized || anonymous)
        {
            operation.Security?.Clear();
            return;
        }

        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
        });
    }
}
