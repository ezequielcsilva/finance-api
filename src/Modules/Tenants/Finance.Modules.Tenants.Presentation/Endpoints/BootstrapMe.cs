using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Tenants.Application.Me;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenants.Presentation.Endpoints;

internal sealed class BootstrapMe : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("me/bootstrap", async (IBootstrapService bootstrapService, CancellationToken cancellationToken) =>
        {
            BootstrapResult result = await bootstrapService.BootstrapAsync(cancellationToken);

            return Results.Ok(new
            {
                result.TenantId,
                result.Plan,
                result.FeatureFlags
            });
        })
        .WithName("BootstrapMe")
        .WithSummary("Bootstrap on first login")
        .WithDescription("Idempotent. Creates UserProfile, default Tenant, Membership (owner), and Subscription (Free) if user has no tenant. Returns tenantId, plan, and feature flags. Call after login; then send X-Tenant-Id.")
        .Produces<object>(StatusCodes.Status200OK, contentType: "application/json")
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithMetadata(new AllowWithoutTenantAttribute { AllowWithoutTenant = true })
        .WithTags(Tags.Tenants);
    }
}
