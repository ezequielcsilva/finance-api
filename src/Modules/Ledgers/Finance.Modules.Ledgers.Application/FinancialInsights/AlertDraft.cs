namespace Finance.Modules.Ledgers.Application.FinancialInsights;

public sealed record AlertDraft(
    string Severity,
    string Code,
    string MessageTemplateKey,
    string Data,
    IReadOnlyList<SuggestedActionDraft> SuggestedActions);

public sealed record SuggestedActionDraft(string Code, string MessageTemplateKey, Uri? TargetUrl);
