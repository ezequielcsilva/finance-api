namespace Finance.Modules.Analytics.Application.Dashboard.GetDashboardSummary;

public sealed record DashboardSummaryResponse(
    decimal Balance,
    decimal BurnRate,
    decimal? TotalObligationsNext30Days = null,
    decimal? TotalCardEstimateNext30Days = null,
    decimal? ProjectedFreeCash = null,
    IReadOnlyList<LedgerBalanceDto>? LedgerBalances = null);

public sealed record LedgerBalanceDto(Guid LedgerId, string LedgerName, decimal Balance);
