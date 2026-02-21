using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.FinancialInsights.GetAlerts;

public interface IGetAlertsHandler
{
    Task<Result<GetAlertsResponse>> Handle(GetAlertsQuery query, CancellationToken cancellationToken = default);
}
