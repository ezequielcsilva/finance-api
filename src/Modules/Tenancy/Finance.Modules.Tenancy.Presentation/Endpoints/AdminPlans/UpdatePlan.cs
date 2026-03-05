using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.Plans.UpdatePlan;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints.AdminPlans;

internal sealed class UpdatePlan : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("tenancy/admin/plans/{planId:guid}", async (Guid planId, [FromBody] Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new UpdatePlanCommand(planId, request.Name, request.IsActive, request.StripeProductId, request.StripePriceId),
                cancellationToken);
            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .WithName("UpdatePlan")
        .WithSummary("Update plan (admin)")
        .WithDescription("Atualiza nome e status ativo do plano. Requer platform-admin.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.PlatformAdmin)
        .WithMetadata(new AllowWithoutTenantAttribute { AllowWithoutTenant = true })
        .WithTags(Tags.Tenants);
    }

    internal sealed class Request
    {
        public string Name { get; init; } = string.Empty;
        public bool IsActive { get; init; }
        public string? StripeProductId { get; init; }
        public string? StripePriceId { get; init; }
    }
}
