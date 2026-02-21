namespace Finance.Modules.Ledger.Application.FinancialInsights.GenerateAdvice;

public sealed record GenerateAdviceResponse(
    string SnapshotHash,
    bool Queued);
