using Finance.Common.Application.Shared;

namespace Finance.Modules.Analytics.Application.Dashboard.GetDashboardSummary;

public sealed record DashboardSummaryResponse(
    decimal Balance,
    decimal BurnRate,
    decimal? TotalObligationsNext30Days = null,
    decimal? TotalPlannedIncomesNext30Days = null,
    decimal? TotalCardEstimateNext30Days = null,
    decimal? ProjectedFreeCash = null,
    IReadOnlyList<LedgerBalanceDto>? LedgerBalances = null);
