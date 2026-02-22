namespace Finance.Modules.Ledgers.Application.FinancialInsights;

public interface IFinancialInsightsOrchestrator
{
    Task RefreshAlertsAsync(
        FinancialInsightsTrigger trigger,
        decimal? transactionAmount = null,
        CancellationToken cancellationToken = default);

    Task RefreshAlertsForTenantAsync(
        Guid tenantId,
        FinancialInsightsTrigger trigger,
        decimal? transactionAmount = null,
        CancellationToken cancellationToken = default);

    void EnqueueAdviceIfEligibleAsync(FinancialInsightsTrigger trigger, decimal? transactionAmount = null);
}
