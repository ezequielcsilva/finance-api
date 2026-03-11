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

    /// <summary>
    /// For endpoints with RequireLedgerAttribute, validates X-Ledger-Id header and sets IScopedLedgerContext.
    /// Must run after UseTenantContext.
    /// </summary>
    internal static IApplicationBuilder UseLedgerContext(this IApplicationBuilder app)
    {
        return app.UseMiddleware<LedgerContextMiddleware>();
    }
}
