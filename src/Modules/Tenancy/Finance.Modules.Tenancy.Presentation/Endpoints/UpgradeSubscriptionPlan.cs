using Finance.Common.Domain;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.Subscriptions.UpgradeSubscriptionPlan;
using Finance.Modules.Tenancy.Domain.Plans;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints;

internal sealed class UpgradeSubscriptionPlan : IEndpoint
{
    private static readonly HashSet<string> ValidPlanCodes =
        [PlanCodes.Free, PlanCodes.PfPlus, PlanCodes.Business, PlanCodes.BusinessPlus];

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("tenants/{tenantId:guid}/subscription", async (Guid tenantId, Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            string planCode = request.Plan.ToUpperInvariant().Replace(" ", "_");
            if (!ValidPlanCodes.Contains(planCode))
            {
                return Results.BadRequest(new { error = "invalid_plan", error_description = "Plano inválido. Use: FREE, PF_PLUS, BUSINESS, BUSINESS_PLUS." });
            }

            Result result = await sender.Send(new UpgradeSubscriptionPlanCommand(tenantId, planCode), cancellationToken);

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
