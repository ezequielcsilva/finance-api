using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Entitlements;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.Subscriptions;

namespace Finance.Modules.Tenancy.Application.Subscriptions.GetSubscription;

internal sealed class GetSubscriptionHandler(
    IEntitlementsProvider entitlementsProvider,
    ISubscriptionRepository subscriptionRepository) : IQueryHandler<GetSubscriptionQuery, SubscriptionResponse?>
{
    public async Task<Result<SubscriptionResponse?>> Handle(GetSubscriptionQuery request, CancellationToken cancellationToken)
    {
        EntitlementsResult? entitlements = await entitlementsProvider.GetEntitlementsAsync(request.TenantId, cancellationToken);
        if (entitlements is null)
        {
            return Result.Success<SubscriptionResponse?>(null);
        }

        Subscription? subscription = await subscriptionRepository.GetActiveByTenantIdAsync(request.TenantId, cancellationToken);
        if (subscription is null)
        {
            return Result.Success<SubscriptionResponse?>(null);
        }

        return Result.Success<SubscriptionResponse?>(new SubscriptionResponse(
            entitlements.PlanCode,
            GetPlanDisplayName(entitlements.PlanCode),
            (int)subscription.Status,
            subscription.CurrentPeriodStartUtc,
            subscription.CurrentPeriodEndUtc,
            subscription.CancelAtPeriodEnd,
            entitlements.FeatureFlags,
            entitlements.MaxAccounts,
            entitlements.MaxCards,
            entitlements.MaxTransactionsPerMonth,
            entitlements.MaxBusinessLedgers,
            entitlements.MaxBusinessTransactionsPerMonth));
    }

    private static string GetPlanDisplayName(string code) => code switch
    {
        "FREE" => "Free",
        "PF_PLUS" => "PF+",
        "BUSINESS" => "Business",
        "BUSINESS_PLUS" => "Business+",
        _ => code
    };
}
