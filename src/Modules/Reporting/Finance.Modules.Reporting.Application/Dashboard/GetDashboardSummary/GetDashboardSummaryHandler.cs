using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;

namespace Finance.Modules.Reporting.Application.Dashboard.GetDashboardSummary;

public sealed class GetDashboardSummaryHandler : IQueryHandler<GetDashboardSummaryQuery, DashboardSummaryResponse>
{
    private readonly IDashboardDataReader _dataReader;
    private readonly ICurrentTenant _currentTenant;

    public GetDashboardSummaryHandler(IDashboardDataReader dataReader, ICurrentTenant currentTenant)
    {
        _dataReader = dataReader;
        _currentTenant = currentTenant;
    }

    public async Task<Result<DashboardSummaryResponse>> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        DashboardDataDto data = await _dataReader.ReadAsync(
            tenantId, request.Year, request.Month, request.LedgerId, cancellationToken);

        var response = new DashboardSummaryResponse(
            Balance: data.TotalBalance,
            BurnRate: data.BurnRate,
            CutoffAtUtc: data.CutoffAtUtc,
            Reserved: data.Reserved,
            Available: data.Available,
            CurrencyCode: data.CurrencyCode,
            TotalObligationsNext30Days: data.TotalObligationsNext30Days,
            TotalPlannedIncomesNext30Days: data.TotalPlannedIncomesNext30Days,
            TotalCardEstimateNext30Days: data.TotalCardEstimateNext30Days,
            ProjectedFreeCash: data.ProjectedFreeCash,
            LedgerBalances: data.LedgerBalances);

        return Result.Success(response);
    }
}
