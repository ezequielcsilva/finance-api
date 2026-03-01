using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.Subscriptions.GetSubscription;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints;

internal sealed class GetSubscription : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("tenancy/subscription", async (
            ICurrentTenant currentTenant,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Guid tenantId = currentTenant.GetRequiredTenantId();
            Result<SubscriptionResponse?> result = await sender.Send(new GetSubscriptionQuery(tenantId), cancellationToken);
            return result.Match(
                r => r is null ? Results.NotFound() : Results.Ok(r),
                ApiResults.Problem);
        })
        .WithName("GetSubscription")
        .WithSummary("Get current subscription")
        .WithDescription("Retorna plano atual, status, período e limites/feature flags para a UI.")
        .Produces<SubscriptionResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags(Tags.Tenants);
    }
}
