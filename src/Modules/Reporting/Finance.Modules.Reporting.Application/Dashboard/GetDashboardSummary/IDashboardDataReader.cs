using Finance.Common.Application.Shared;

namespace Finance.Modules.Reporting.Application.Dashboard.GetDashboardSummary;

public interface IDashboardDataReader
{
    Task<DashboardDataDto> ReadAsync(Guid tenantId, int? year, int? month, Guid? ledgerId, CancellationToken cancellationToken = default);
}

public sealed record DashboardDataDto(
    decimal TotalBalance,
    decimal BurnRate,
    DateTime CutoffAtUtc,
    decimal Reserved,
    decimal Available,
    string CurrencyCode,
    decimal TotalObligationsNext30Days,
    decimal? TotalPlannedIncomesNext30Days,
    decimal TotalCardEstimateNext30Days,
    decimal ProjectedFreeCash,
    IReadOnlyList<LedgerBalanceDto> LedgerBalances);
