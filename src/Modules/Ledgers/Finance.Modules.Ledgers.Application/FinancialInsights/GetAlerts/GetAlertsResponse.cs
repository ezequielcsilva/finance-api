namespace Finance.Modules.Ledgers.Application.FinancialInsights.GetAlerts;

public sealed record GetAlertsResponse(IReadOnlyList<AlertDto> Alerts);

public sealed record AlertDto(
    Guid Id,
    string Severity,
    string Code,
    string MessageTemplateKey,
    string Data,
    string SuggestedActions,
    DateTime CreatedAtUtc);
