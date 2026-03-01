namespace Finance.Modules.Tenancy.Application.Entitlements;

public sealed record EntitlementsResult(
    string PlanCode,
    int MaxPfLedgers,
    int MaxBusinessLedgers,
    int MaxAccounts,
    int MaxCards,
    int MaxTransactionsPerMonth,
    int MaxBusinessTransactionsPerMonth,
    IReadOnlyDictionary<string, bool> FeatureFlags);
