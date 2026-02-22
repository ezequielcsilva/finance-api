using Finance.Common.Infrastructure.Authentication;
using Finance.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Http;

namespace Finance.Api.Middleware;

internal sealed class TenantRequirementMiddleware
{
    private readonly RequestDelegate _next;

    public TenantRequirementMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Endpoint? endpoint = context.GetEndpoint();

        if (endpoint != null &&
            context.User.Identity?.IsAuthenticated == true &&
            !endpoint.Metadata.GetMetadata<AllowWithoutTenantAttribute>()?.AllowWithoutTenant == true)
        {
            Guid? tenantId = context.User.GetTenantId();

            if (tenantId == null)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new
                {
                    Title = "Tenant required",
                    Status = StatusCodes.Status403Forbidden,
                    Detail = "This endpoint requires a tenant_id claim in the token"
                });
                return;
            }
        }

        await _next(context);
    }
}
