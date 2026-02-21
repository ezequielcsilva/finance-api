using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;

namespace Finance.Modules.Analytics.Application.Dashboard.GetDashboardSummary;

public sealed class GetDashboardSummaryHandler : IGetDashboardSummaryHandler
{
    private readonly ICurrentTenant _currentTenant;

    public GetDashboardSummaryHandler(ICurrentTenant currentTenant)
    {
        _currentTenant = currentTenant;
    }

    public async Task<Result<DashboardSummaryResponse>> Handle(GetDashboardSummaryQuery query, CancellationToken cancellationToken)
    {
        await Task.CompletedTask;

        var tenantId = _currentTenant.GetRequiredTenantId();

        var response = new DashboardSummaryResponse(
            Balance: 0m,
            BurnRate: 0m);

        return Result.Success(response);
    }
}
