using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.Reporting.Application.Dashboard.GetBudgetVsActual;

public sealed record GetBudgetVsActualQuery(
    int Year,
    int Month,
    Guid? LedgerId = null) : IQuery<BudgetVsActualResponse>;
