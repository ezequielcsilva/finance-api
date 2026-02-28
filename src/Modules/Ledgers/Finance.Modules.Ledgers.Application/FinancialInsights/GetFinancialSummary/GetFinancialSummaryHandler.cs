using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Application.FinancialInsights.GetFinancialSummary;

public sealed class GetFinancialSummaryHandler : IQueryHandler<GetFinancialSummaryQuery, FinancialSummaryResponse?>
{
    private readonly IFinancialSnapshotReader _snapshotReader;
    private readonly ICurrentTenant _currentTenant;

    public GetFinancialSummaryHandler(IFinancialSnapshotReader snapshotReader, ICurrentTenant currentTenant)
    {
        _snapshotReader = snapshotReader;
        _currentTenant = currentTenant;
    }

    public async Task<Result<FinancialSummaryResponse?>> Handle(GetFinancialSummaryQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();
        FinancialSnapshot? snapshot = await _snapshotReader.ReadAsync(tenantId, cancellationToken).ConfigureAwait(false);
        if (snapshot is null)
        {
            return Result.Success<FinancialSummaryResponse?>(null);
        }

        var response = new FinancialSummaryResponse(
            TotalBalance: snapshot.TotalBalance,
            MonthlyIncome: snapshot.MonthlyIncome,
            TotalBalanceProjected: snapshot.TotalBalanceProjected,
            PlannedIncomes30d: snapshot.PlannedIncomes30d,
            Obligations30d: snapshot.Obligations30d,
            ProjectedFreeCash30d: snapshot.ProjectedFreeCash30d,
            MonthlyCommitment: snapshot.MonthlyCommitment,
            LedgerBalances: snapshot.LedgerBalances);

        return Result.Success<FinancialSummaryResponse?>(response);
    }
}
