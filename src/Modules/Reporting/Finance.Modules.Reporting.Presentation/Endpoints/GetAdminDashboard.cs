using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Reporting.Presentation.Endpoints;

internal sealed class GetAdminDashboard : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("dashboard/admin", () =>
        {
            return Results.Ok(new
            {
                Message = "Platform admin dashboard",
                Timestamp = DateTime.UtcNow
            });
        })
        .WithName("GetAdminDashboard")
        .WithSummary("Admin dashboard (PlatformAdmin only)")
        .WithDescription("Returns platform admin dashboard data. Requires platform-admin role. Ignores plan limits.")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .RequireAuthorization(AuthorizationPolicies.PlatformAdmin)
        .WithMetadata(new AllowWithoutTenantAttribute { AllowWithoutTenant = true })
        .WithTags(Tags.Reporting);
    }
}
