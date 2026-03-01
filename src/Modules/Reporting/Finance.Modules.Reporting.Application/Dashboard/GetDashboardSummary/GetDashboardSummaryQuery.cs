using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.Reporting.Application.Dashboard.GetDashboardSummary;

public sealed record GetDashboardSummaryQuery(
    int? Year = null,
    int? Month = null,
    Guid? LedgerId = null) : IQuery<DashboardSummaryResponse>;
