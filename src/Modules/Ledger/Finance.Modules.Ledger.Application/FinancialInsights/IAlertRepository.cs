using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.FinancialInsights;

public interface IAlertRepository
{
    Task AddRangeAsync(IEnumerable<Alert> alerts, CancellationToken cancellationToken = default);

    Task DeactivateByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Alert>> GetActiveByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
