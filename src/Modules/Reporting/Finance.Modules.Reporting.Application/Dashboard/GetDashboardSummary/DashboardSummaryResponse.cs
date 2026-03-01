using Finance.Common.Application.Shared;

namespace Finance.Modules.Reporting.Application.Dashboard.GetDashboardSummary;

public sealed record DashboardSummaryResponse(
    decimal Balance,
    decimal BurnRate,
    DateTime CutoffAtUtc,
    decimal Reserved = 0,
    decimal Available = 0,
    string CurrencyCode = "BRL",
    decimal? TotalObligationsNext30Days = null,
    decimal? TotalPlannedIncomesNext30Days = null,
    decimal? TotalCardEstimateNext30Days = null,
    decimal? ProjectedFreeCash = null,
    IReadOnlyList<LedgerBalanceDto>? LedgerBalances = null);
