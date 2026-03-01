using Finance.Common.Application.Tenancy;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Application.Entitlements;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Api.Endpoints;

internal sealed class GetTenantUsage : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("metrics/usage", async (
            ITransactionRepository transactionRepository,
            IEntitlementsProvider entitlementsProvider,
            ICurrentTenant currentTenant,
            int? year,
            int? month,
            CancellationToken cancellationToken) =>
        {
            Guid tenantId = currentTenant.GetRequiredTenantId();

            DateTime utcNow = DateTime.UtcNow;
            int effectiveYear = year ?? utcNow.Year;
            int effectiveMonth = month ?? utcNow.Month;

            EntitlementsResult? entitlements = await entitlementsProvider.GetEntitlementsAsync(tenantId, cancellationToken);
            int limit = entitlements?.MaxTransactionsPerMonth ?? 50;

            int transactionsThisMonth = await transactionRepository.CountByTenantAndMonthAsync(
                tenantId,
                effectiveYear,
                effectiveMonth,
                cancellationToken);

            return Results.Ok(new
            {
                plan = entitlements?.PlanCode ?? "FREE",
                year = effectiveYear,
                month = effectiveMonth,
                transactionsThisMonth,
                transactionsLimit = limit,
                percentUsed = Math.Round(100.0 * transactionsThisMonth / limit, 2)
            });
        })
        .WithName("GetTenantUsage")
        .WithSummary("Usage metrics")
        .WithDescription("Returns usage metrics for the current tenant: transactions in the period, plan limits.")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .RequireAuthorization(AuthorizationPolicies.TenantUser)
        .WithTags("Metrics");
    }
}
