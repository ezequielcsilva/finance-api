namespace Finance.Modules.Ledgers.Application.FinancialInsights.GenerateAdvice;

public sealed record GenerateAdviceResponse(
    string SnapshotHash,
    bool Queued);
