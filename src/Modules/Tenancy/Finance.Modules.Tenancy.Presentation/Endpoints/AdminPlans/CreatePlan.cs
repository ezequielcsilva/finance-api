using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Common.Presentation.Results;
using Finance.Modules.Tenancy.Application.Plans.CreatePlan;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Modules.Tenancy.Presentation.Endpoints.AdminPlans;

internal sealed class CreatePlan : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("tenancy/admin/plans", async ([FromBody] Request request, ISender sender, CancellationToken cancellationToken) =>
        {
            if (request.Entitlements is null)
            {
                return Results.BadRequest(new { error = "Entitlements required", error_description = "O objeto entitlements é obrigatório." });
            }

            var command = new CreatePlanCommand(
                request.Code,
                request.Name,
                request.IsActive,
                request.SortOrder,
                request.StripeProductId,
                request.StripePriceId,
                request.Entitlements.MaxPfLedgers,
                request.Entitlements.MaxBusinessLedgers,
                request.Entitlements.MaxAccounts,
                request.Entitlements.MaxCards,
                request.Entitlements.MaxTransactionsPerMonth,
                request.Entitlements.MaxBusinessTransactionsPerMonth,
                request.Entitlements.FeaturePjReportingEnabled,
                request.Entitlements.FeatureAttachmentsEnabled,
                request.Entitlements.FeatureImportEnabled,
                request.Entitlements.FeatureWebhooksEnabled,
                request.Entitlements.FeatureAdvancedProjectionEnabled,
                request.Entitlements.FeatureBusinessLedgerEnabled,
                request.Entitlements.FeatureFullPjEnabled);

            var result = await sender.Send(command, cancellationToken);

            if (result.IsSuccess)
            {
                return Results.Created($"/api/v1/tenancy/admin/plans/{result.Value}", new { Id = result.Value });
            }

            return ApiResults.Problem(result);
        })
        .WithName("CreatePlan")
        .WithSummary("Create plan (admin)")
        .WithDescription("Cria um novo plano com entitlements. Requer platform-admin.")
        .Produces(StatusCodes.Status201Created)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .RequireAuthorization(AuthorizationPolicies.PlatformAdmin)
        .WithMetadata(new AllowWithoutTenantAttribute { AllowWithoutTenant = true })
        .WithTags(Tags.Tenants);
    }

    internal sealed class Request
    {
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public bool IsActive { get; init; } = true;
        public int SortOrder { get; init; }
        public string? StripeProductId { get; init; }
        public string? StripePriceId { get; init; }
        public EntitlementsRequest Entitlements { get; init; } = null!;
    }

    internal sealed class EntitlementsRequest
    {
        public int MaxPfLedgers { get; init; }
        public int MaxBusinessLedgers { get; init; }
        public int MaxAccounts { get; init; }
        public int MaxCards { get; init; }
        public int MaxTransactionsPerMonth { get; init; }
        public int MaxBusinessTransactionsPerMonth { get; init; }
        public bool FeaturePjReportingEnabled { get; init; }
        public bool FeatureAttachmentsEnabled { get; init; }
        public bool FeatureImportEnabled { get; init; }
        public bool FeatureWebhooksEnabled { get; init; }
        public bool FeatureAdvancedProjectionEnabled { get; init; }
        public bool FeatureBusinessLedgerEnabled { get; init; }
        public bool FeatureFullPjEnabled { get; init; }
    }
}
