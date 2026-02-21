namespace Finance.Api.Middleware;

internal static class MiddlewareExtensions
{
    internal static IApplicationBuilder UseTenantRequirement(this IApplicationBuilder app)
    {
        app.UseMiddleware<TenantRequirementMiddleware>();

        return app;
    }
}
