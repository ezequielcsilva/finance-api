using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenants.Application.Subscriptions.UpgradeSubscriptionPlan;
using Finance.Modules.Tenants.Domain;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenants.Presentation.Endpoints;

internal sealed class UpgradeSubscriptionPlan : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("tenants/{tenantId:guid}/subscription", async (Guid tenantId, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            if (!Enum.TryParse<Plan>(request.Plan, ignoreCase: true, out Plan plan))
            {
                return Results.BadRequest(new { error = "invalid_plan", error_description = "Plano inválido. Use: Free, Pro ou Business." });
            }

            Result result = await sender.Send(new UpgradeSubscriptionPlanCommand(tenantId, plan), cancellationToken);

            return result.Match(
                () => Results.NoContent(),
                ApiResults.Problem);
        })
        .WithName("UpgradeSubscriptionPlan")
        .WithSummary("Upgrade subscription plan")
        .WithDescription("Atualiza o plano da assinatura do tenant. Planos pagos (Pro, Business) habilitam o ledger PJ (Business). Requer platform-admin.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthorizationPolicies.PlatformAdmin)
        .WithMetadata(new AllowWithoutTenantAttribute { AllowWithoutTenant = true })
        .WithTags(Tags.Tenants);
    }

    internal sealed class Request
    {
        public string Plan { get; init; } = string.Empty;
    }
}
