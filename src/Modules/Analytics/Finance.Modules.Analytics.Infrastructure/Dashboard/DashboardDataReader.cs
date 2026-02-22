using Finance.Common.Application.Clock;
using Finance.Common.Application.Shared;
using Finance.Modules.Analytics.Application.Dashboard.GetDashboardSummary;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Analytics.Infrastructure.Dashboard;

internal sealed class DashboardDataReader : IDashboardDataReader
{
    private readonly Analytics.Infrastructure.Database.AnalyticsDbContext _dbContext;
    private readonly IDateTimeProvider _dateTimeProvider;

    public DashboardDataReader(
        Analytics.Infrastructure.Database.AnalyticsDbContext dbContext,
        IDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<DashboardDataDto> ReadAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        List<LedgerBalanceDto> ledgerBalances = await _dbContext.LedgerBalanceSnapshots
            .Where(x => x.TenantId == tenantId)
            .Select(x => new LedgerBalanceDto(x.LedgerId, x.LedgerName, x.Balance))
            .ToListAsync(cancellationToken);

        decimal totalBalance = ledgerBalances.Sum(b => b.Balance);

        var today = DateOnly.FromDateTime(_dateTimeProvider.UtcNow);
        DateOnly endDate = today.AddDays(30);

        decimal obligations = await _dbContext.ObligationSnapshots
            .Where(x => x.TenantId == tenantId
                && x.PlannedDate >= today
                && x.PlannedDate <= endDate
                && x.Status == "Planned"
                && x.Amount < 0)
            .SumAsync(x => Math.Abs(x.Amount), cancellationToken);

        decimal cardEstimate = 0m;
        decimal projectedFreeCash = totalBalance - obligations - cardEstimate;

        return new DashboardDataDto(
            TotalBalance: totalBalance,
            BurnRate: 0m,
            TotalObligationsNext30Days: obligations,
            TotalCardEstimateNext30Days: cardEstimate,
            ProjectedFreeCash: projectedFreeCash,
            LedgerBalances: ledgerBalances);
    }
}
