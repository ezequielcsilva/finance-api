using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.FinancialInsights.GetAlerts;

public sealed class GetAlertsHandler : IQueryHandler<GetAlertsQuery, GetAlertsResponse>
{
    private readonly IAlertRepository _alertRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetAlertsHandler(IAlertRepository alertRepository, ICurrentTenant currentTenant)
    {
        _alertRepository = alertRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<GetAlertsResponse>> Handle(GetAlertsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<Alert> alerts = await _alertRepository.GetActiveByTenantAsync(tenantId, cancellationToken);

        var dtos = alerts.Select(a => new AlertDto(
            a.Id,
            a.Severity,
            a.Code,
            a.MessageTemplateKey,
            a.Data,
            a.SuggestedActions,
            a.CreatedAtUtc)).ToList();

        return Result.Success(new GetAlertsResponse(dtos));
    }
}
