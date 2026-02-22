namespace Finance.Modules.Ledgers.Application.FinancialInsights;

public interface IAiAdviceProvider
{
    Task<AiAdviceProviderResult> GetAdviceAsync(
        string prompt,
        CancellationToken cancellationToken = default);
}

public sealed record AiAdviceProviderResult(
    bool Success,
    string? ResponseSummary,
    int? PromptTokens,
    int? CompletionTokens);
