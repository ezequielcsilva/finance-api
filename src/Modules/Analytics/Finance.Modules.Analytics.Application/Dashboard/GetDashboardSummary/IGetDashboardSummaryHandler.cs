using Finance.Common.Domain;

namespace Finance.Modules.Analytics.Application.Dashboard.GetDashboardSummary;

public interface IGetDashboardSummaryHandler
{
    Task<Result<DashboardSummaryResponse>> Handle(GetDashboardSummaryQuery query, CancellationToken cancellationToken);
}
