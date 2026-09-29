using Microsoft.AspNetCore.Builder;

namespace Tomouh.Shared.Kernel.CommonBehaviors;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder app)
    {
        return app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
    }
}