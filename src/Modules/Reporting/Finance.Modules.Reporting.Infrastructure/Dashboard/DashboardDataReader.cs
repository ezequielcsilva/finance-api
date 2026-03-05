using Finance.Common.Application.Clock;
using Finance.Common.Application.Shared;
using Finance.Modules.Cash.IntegrationEvents;
using Finance.Modules.CreditCards.IntegrationEvents;
using Finance.Modules.Reporting.Application.Dashboard.GetDashboardSummary;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Reporting.Infrastructure.Dashboard;

internal sealed class DashboardDataReader : IDashboardDataReader
{
    private readonly Finance.Modules.Reporting.Infrastructure.Database.ReportingDbContext _dbContext;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IRecurringRuleProjectionReader _recurringRuleProjectionReader;
    private readonly ICardStatementBalanceReader _cardStatementBalanceReader;

    public DashboardDataReader(
        Finance.Modules.Reporting.Infrastructure.Database.ReportingDbContext dbContext,
        IDateTimeProvider dateTimeProvider,
        IRecurringRuleProjectionReader recurringRuleProjectionReader,
        ICardStatementBalanceReader cardStatementBalanceReader)
    {
        _dbContext = dbContext;
        _dateTimeProvider = dateTimeProvider;
        _recurringRuleProjectionReader = recurringRuleProjectionReader;
        _cardStatementBalanceReader = cardStatementBalanceReader;
    }

    public async Task<DashboardDataDto> ReadAsync(Guid tenantId, int? year, int? month, Guid? ledgerId, CancellationToken cancellationToken = default)
    {
        DateTime cutoffUtc = ComputeCutoff(year, month);

        IQueryable<Finance.Modules.Reporting.Domain.LedgerBalanceSnapshot> query = _dbContext.LedgerBalanceSnapshots.Where(x => x.TenantId == tenantId);
        if (ledgerId.HasValue)
        {
            query = query.Where(x => x.LedgerId == ledgerId.Value);
        }

        List<LedgerBalanceDto> ledgerBalances = await query
            .Select(x => new LedgerBalanceDto(x.LedgerId, x.LedgerName, x.Balance, x.LedgerType))
            .ToListAsync(cancellationToken);

        decimal totalBalance = ledgerBalances.Sum(b => b.Balance);
        decimal reserved = 0m;
        decimal available = totalBalance - reserved;

        var today = DateOnly.FromDateTime(_dateTimeProvider.UtcNow);
        DateOnly endDate = today.AddDays(30);

        decimal obligationSnapshots = await _dbContext.ObligationSnapshots
            .Where(x => x.TenantId == tenantId
                && x.PlannedDate >= today
                && x.PlannedDate <= endDate
                && x.Status == "Planned"
                && x.Amount < 0)
            .SumAsync(x => Math.Abs(x.Amount), cancellationToken);

        decimal plannedIncomesSnapshots = await _dbContext.ObligationSnapshots
            .Where(x => x.TenantId == tenantId
                && x.PlannedDate >= today
                && x.PlannedDate <= endDate
                && x.Status == "Planned"
                && x.Amount > 0)
            .SumAsync(x => x.Amount, cancellationToken);

        (decimal recurringObligations, decimal recurringPlannedIncomes) = await _recurringRuleProjectionReader
            .GetProjectedAmountsAsync(tenantId, today, endDate, cancellationToken);

        IReadOnlyList<CardStatementBalanceDto> statementBalances = await _cardStatementBalanceReader
            .GetByDueDateRangeAsync(tenantId, null, today, endDate, ledgerId, cancellationToken);

        decimal cardEstimate = statementBalances
            .Where(x => x.Balance > 0m)
            .Sum(x => x.Balance);

        decimal obligations = obligationSnapshots + recurringObligations;
        decimal plannedIncomes = plannedIncomesSnapshots + recurringPlannedIncomes;

        decimal projectedFreeCash = totalBalance + plannedIncomes - obligations - cardEstimate;

        return new DashboardDataDto(
            TotalBalance: totalBalance,
            BurnRate: 0m,
            CutoffAtUtc: cutoffUtc,
            Reserved: reserved,
            Available: available,
            CurrencyCode: "BRL",
            TotalObligationsNext30Days: obligations,
            TotalPlannedIncomesNext30Days: plannedIncomes,
            TotalCardEstimateNext30Days: cardEstimate,
            ProjectedFreeCash: projectedFreeCash,
            LedgerBalances: ledgerBalances);
    }

    private DateTime ComputeCutoff(int? year, int? month)
    {
        DateTime now = _dateTimeProvider.UtcNow;
        if (year.HasValue && month.HasValue)
        {
            int y = year.Value;
            int m = month.Value;
            return new DateTime(y, m, DateTime.DaysInMonth(y, m), 23, 59, 59, DateTimeKind.Utc);
        }
        return now;
    }
}
