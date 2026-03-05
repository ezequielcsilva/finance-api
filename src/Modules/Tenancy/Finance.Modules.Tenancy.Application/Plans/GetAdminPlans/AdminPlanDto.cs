namespace Finance.Modules.Tenancy.Application.Plans.GetAdminPlans;

public sealed record AdminPlanDto(
    Guid Id,
    string Code,
    string Name,
    bool IsActive,
    int SortOrder,
    string? StripeProductId,
    string? StripePriceId,
    DateTime CreatedAtUtc,
    AdminPlanEntitlementsDto? Entitlements);

public sealed record AdminPlanEntitlementsDto(
    int MaxPfLedgers,
    int MaxBusinessLedgers,
    int MaxAccounts,
    int MaxCards,
    int MaxTransactionsPerMonth,
    int MaxBusinessTransactionsPerMonth,
    bool FeaturePjReportingEnabled,
    bool FeatureAttachmentsEnabled,
    bool FeatureImportEnabled,
    bool FeatureWebhooksEnabled,
    bool FeatureAdvancedProjectionEnabled,
    bool FeatureBusinessLedgerEnabled,
    bool FeatureFullPjEnabled);
