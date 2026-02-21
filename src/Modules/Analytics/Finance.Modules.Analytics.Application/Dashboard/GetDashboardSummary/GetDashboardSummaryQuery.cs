using Finance.Common.Domain;

namespace Finance.Modules.Analytics.Application.Dashboard.GetDashboardSummary;

public sealed record GetDashboardSummaryQuery() : IQuery<DashboardSummaryResponse>;
