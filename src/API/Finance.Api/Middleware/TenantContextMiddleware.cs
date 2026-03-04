using Finance.Common.Application.Tenancy;
using Finance.Common.Infrastructure.Authentication;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Microsoft.AspNetCore.Http;

namespace Finance.Api.Middleware;

internal sealed class TenantContextMiddleware
{
    private const string TenantIdHeaderName = "X-Tenant-Id";
    private readonly RequestDelegate _next;

    public TenantContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IScopedTenantContext scopedTenantContext,
        IMembershipRepository membershipRepository)
    {
        Endpoint? endpoint = context.GetEndpoint();

        if (endpoint == null)
        {
            await _next(context);
            return;
        }

        bool allowWithoutTenant =
            endpoint.Metadata.GetMetadata<AllowWithoutTenantAttribute>()?.AllowWithoutTenant == true ||
            context.Request.Path.StartsWithSegments("/health", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.StartsWithSegments("/scalar", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.StartsWithSegments("/swagger", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.StartsWithSegments("/openapi", StringComparison.OrdinalIgnoreCase);

        if (allowWithoutTenant)
        {
            if (context.Request.Headers.TryGetValue(TenantIdHeaderName, out Microsoft.Extensions.Primitives.StringValues value) &&
                Guid.TryParse(value, out Guid parsedTenantId))
            {
                scopedTenantContext.Set(parsedTenantId);
            }

            await _next(context);
            return;
        }

        if (context.User.Identity?.IsAuthenticated != true)
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(TenantIdHeaderName, out Microsoft.Extensions.Primitives.StringValues tenantIdHeader) ||
            !Guid.TryParse(tenantIdHeader, out Guid tenantId))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new
            {
                Title = "Tenant required",
                Status = StatusCodes.Status403Forbidden,
                Detail = $"Header '{TenantIdHeaderName}' is required and must be a valid GUID"
            });
            return;
        }

        if (context.User.IsInRole(AuthorizationPolicies.RolePlatformAdmin))
        {
            scopedTenantContext.Set(tenantId);
            await _next(context);
            return;
        }

        Guid userId = context.User.GetUserId();
        bool isMember = await membershipRepository.ExistsInTenantAsync(tenantId, userId, context.RequestAborted);

        if (!isMember)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new
            {
                Title = "Forbidden",
                Status = StatusCodes.Status403Forbidden,
                Detail = "You are not a member of this tenant"
            });
            return;
        }

        scopedTenantContext.Set(tenantId);
        await _next(context);
    }
}
