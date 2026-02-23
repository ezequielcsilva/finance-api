using Finance.Common.Application.Tenancy;
using Finance.Common.Presentation.Authorization;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Tenants.Application.Subscriptions;
using Finance.Modules.Tenants.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Finance.Api.Endpoints;

internal sealed class GetTenantUsage : IEndpoint
{
    private const int FreeTransactionsPerMonth = 50;
    private const int ProTransactionsPerMonth = 500;
    private const int BusinessTransactionsPerMonth = 10_000;

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("metrics/usage", async (
            ITransactionRepository transactionRepository,
            ISubscriptionRepository subscriptionRepository,
            ICurrentTenant currentTenant,
            int? year,
            int? month,
            CancellationToken cancellationToken) =>
        {
            Guid tenantId = currentTenant.GetRequiredTenantId();

            DateTime utcNow = DateTime.UtcNow;
            int effectiveYear = year ?? utcNow.Year;
            int effectiveMonth = month ?? utcNow.Month;

            Subscription? subscription = await subscriptionRepository.GetActiveByTenantIdAsync(tenantId, cancellationToken);
            Plan plan = subscription?.Plan ?? Plan.Free;

            int transactionsThisMonth = await transactionRepository.CountByTenantAndMonthAsync(
                tenantId,
                effectiveYear,
                effectiveMonth,
                cancellationToken);

            int? limit = plan switch
            {
                Plan.Free => FreeTransactionsPerMonth,
                Plan.Pro => ProTransactionsPerMonth,
                Plan.Business => BusinessTransactionsPerMonth,
                _ => FreeTransactionsPerMonth
            };

            return Results.Ok(new
            {
                plan = plan.ToString(),
                year = effectiveYear,
                month = effectiveMonth,
                transactionsThisMonth,
                transactionsLimit = limit,
                percentUsed = limit.HasValue ? Math.Round(100.0 * transactionsThisMonth / limit.Value, 2) : (double?)null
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
