namespace Finance.Modules.Ledgers.Infrastructure.FinancialInsights;

public sealed class FinancialInsightsOptions
{
    public const string SectionName = "Ledger:FinancialInsights";

    public decimal MonthlyCommitmentIncreasePctThreshold { get; set; } = 15m;

    public decimal BillsCluster15To20RatioThreshold { get; set; } = 35m;

    public decimal CardUtilizationPctThreshold { get; set; } = 80m;

    public decimal LargeTransactionAmountThreshold { get; set; } = 2000m;

    public int MinHoursBetweenAiCalls { get; set; } = 6;

    public string? AiProviderBaseUrl { get; set; }

    public string? AiProviderApiKey { get; set; }

    public string AiProviderModel { get; set; } = "gpt-4o-mini";

    public int AiProviderTimeoutSeconds { get; set; } = 30;
}
