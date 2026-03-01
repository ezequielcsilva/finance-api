namespace Finance.Modules.Tenancy.Application.Subscriptions.GetSubscription;

public sealed record SubscriptionResponse(
    string PlanCode,
    string PlanName,
    int Status,
    DateTime? CurrentPeriodStartUtc,
    DateTime? CurrentPeriodEndUtc,
    bool CancelAtPeriodEnd,
    IReadOnlyDictionary<string, bool> FeatureFlags,
    int MaxAccounts,
    int MaxCards,
    int MaxTransactionsPerMonth,
    int MaxBusinessLedgers,
    int MaxBusinessTransactionsPerMonth);
