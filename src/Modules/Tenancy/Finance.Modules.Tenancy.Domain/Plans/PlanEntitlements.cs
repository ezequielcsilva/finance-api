namespace Finance.Modules.Tenancy.Domain.Plans;

/// <summary>
/// Limites e feature flags por plano. 1:1 com Plan.
/// </summary>
public sealed class PlanEntitlements
{
    private PlanEntitlements()
    {
    }

    public Guid PlanId { get; private set; }
    public Plan Plan { get; private set; } = null!;

    // Limites
    public int MaxPfLedgers { get; private set; }
    public int MaxBusinessLedgers { get; private set; }
    public int MaxAccounts { get; private set; }
    public int MaxCards { get; private set; }
    public int MaxTransactionsPerMonth { get; private set; }
    public int MaxBusinessTransactionsPerMonth { get; private set; }

    // Feature flags (JSONB alternative: usamos colunas boolean para simplicidade)
    public bool FeaturePjReportingEnabled { get; private set; }
    public bool FeatureAttachmentsEnabled { get; private set; }
    public bool FeatureImportEnabled { get; private set; }
    public bool FeatureWebhooksEnabled { get; private set; }
    public bool FeatureAdvancedProjectionEnabled { get; private set; }
    public bool FeatureBusinessLedgerEnabled { get; private set; }
    public bool FeatureFullPjEnabled { get; private set; }

    public static PlanEntitlements Create(
        Guid planId,
        int maxPfLedgers,
        int maxBusinessLedgers,
        int maxAccounts,
        int maxCards,
        int maxTransactionsPerMonth,
        int maxBusinessTransactionsPerMonth,
        bool featurePjReportingEnabled,
        bool featureAttachmentsEnabled,
        bool featureImportEnabled,
        bool featureWebhooksEnabled,
        bool featureAdvancedProjectionEnabled,
        bool featureBusinessLedgerEnabled,
        bool featureFullPjEnabled)
    {
        return new PlanEntitlements
        {
            PlanId = planId,
            MaxPfLedgers = maxPfLedgers,
            MaxBusinessLedgers = maxBusinessLedgers,
            MaxAccounts = maxAccounts,
            MaxCards = maxCards,
            MaxTransactionsPerMonth = maxTransactionsPerMonth,
            MaxBusinessTransactionsPerMonth = maxBusinessTransactionsPerMonth,
            FeaturePjReportingEnabled = featurePjReportingEnabled,
            FeatureAttachmentsEnabled = featureAttachmentsEnabled,
            FeatureImportEnabled = featureImportEnabled,
            FeatureWebhooksEnabled = featureWebhooksEnabled,
            FeatureAdvancedProjectionEnabled = featureAdvancedProjectionEnabled,
            FeatureBusinessLedgerEnabled = featureBusinessLedgerEnabled,
            FeatureFullPjEnabled = featureFullPjEnabled
        };
    }
}
