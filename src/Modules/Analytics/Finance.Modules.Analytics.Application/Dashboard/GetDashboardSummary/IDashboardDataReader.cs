using Finance.Common.Application.Shared;

namespace Finance.Modules.Analytics.Application.Dashboard.GetDashboardSummary;

public interface IDashboardDataReader
{
    Task<DashboardDataDto> ReadAsync(Guid tenantId, CancellationToken cancellationToken = default);
}

public sealed record DashboardDataDto(
    decimal TotalBalance,
    decimal BurnRate,
    decimal TotalObligationsNext30Days,
    decimal? TotalPlannedIncomesNext30Days,
    decimal TotalCardEstimateNext30Days,
    decimal ProjectedFreeCash,
    IReadOnlyList<LedgerBalanceDto> LedgerBalances);
