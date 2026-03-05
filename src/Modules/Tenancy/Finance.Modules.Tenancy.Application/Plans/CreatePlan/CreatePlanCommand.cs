using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Plans.CreatePlan;

public sealed record CreatePlanCommand(
    string Code,
    string Name,
    bool IsActive,
    int SortOrder,
    string? StripeProductId,
    string? StripePriceId,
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
    bool FeatureFullPjEnabled) : ICommand<Guid>;
