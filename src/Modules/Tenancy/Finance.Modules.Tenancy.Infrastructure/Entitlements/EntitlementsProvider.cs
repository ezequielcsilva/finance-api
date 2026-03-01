using Finance.Modules.Tenancy.Application.Entitlements;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.Plans;
using Finance.Modules.Tenancy.Domain.Subscriptions;

namespace Finance.Modules.Tenancy.Infrastructure.Entitlements;

internal sealed class EntitlementsProvider(
    ISubscriptionRepository subscriptionRepository,
    IPlanRepository planRepository) : IEntitlementsProvider
{
    public async Task<EntitlementsResult?> GetEntitlementsAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        Subscription? subscription = await subscriptionRepository.GetActiveByTenantIdAsync(tenantId, cancellationToken);
        if (subscription is null)
        {
            return null;
        }

        Plan? plan = await planRepository.GetByIdAsync(subscription.PlanId, cancellationToken);
        if (plan is null || plan.Entitlements is null)
        {
            return null;
        }

        PlanEntitlements e = plan.Entitlements;
        Dictionary<string, bool> flags = new()
        {
            ["Advice"] = plan.Code != PlanCodes.Free,
            ["Import"] = e.FeatureImportEnabled,
            ["Webhooks"] = e.FeatureWebhooksEnabled,
            ["AdvancedProjection"] = e.FeatureAdvancedProjectionEnabled,
            ["BusinessLedger"] = e.FeatureBusinessLedgerEnabled,
            ["PjReporting"] = e.FeaturePjReportingEnabled,
            ["Attachments"] = e.FeatureAttachmentsEnabled,
            ["FullPj"] = e.FeatureFullPjEnabled
        };

        return new EntitlementsResult(
            plan.Code,
            e.MaxPfLedgers,
            e.MaxBusinessLedgers,
            e.MaxAccounts,
            e.MaxCards,
            e.MaxTransactionsPerMonth,
            e.MaxBusinessTransactionsPerMonth,
            flags);
    }
}
