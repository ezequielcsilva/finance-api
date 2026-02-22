namespace Finance.Api.Middleware;

internal static class MiddlewareExtensions
{
    /// <summary>
    /// Resolves tenant from X-Tenant-Id header, validates membership (or allows platform-admin),
    /// and sets IScopedTenantContext. Must run after UseAuthentication and before UseAuthorization.
    /// </summary>
    internal static IApplicationBuilder UseTenantContext(this IApplicationBuilder app)
    {
        return app.UseMiddleware<TenantContextMiddleware>();
    }
}
