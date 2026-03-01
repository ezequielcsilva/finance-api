using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.Reporting.Application.Dashboard.GetDashboardByCategory;

public sealed record GetDashboardByCategoryQuery(
    int? Year = null,
    int? Month = null,
    Guid? LedgerId = null,
    string? Type = null) : IQuery<DashboardByCategoryResponse>;
