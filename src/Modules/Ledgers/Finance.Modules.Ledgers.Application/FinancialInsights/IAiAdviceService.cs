namespace Finance.Modules.Ledgers.Application.FinancialInsights;

public interface IAiAdviceService
{
    Task<AiAdviceResult> GenerateAdviceAsync(
        Guid tenantId,
        FinancialInsightsTrigger trigger,
        FinancialSnapshot snapshot,
        CancellationToken cancellationToken = default);
}

public sealed record AiAdviceResult(
    bool Success,
    bool SkippedByDedupe,
    bool SkippedByRateLimit,
    string? SnapshotHash,
    string? ResponseSummary);
