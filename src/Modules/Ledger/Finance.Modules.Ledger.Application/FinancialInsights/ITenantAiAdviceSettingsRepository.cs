using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.FinancialInsights;

public interface ITenantAiAdviceSettingsRepository
{
    Task<TenantAiAdviceSettings?> FindByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);

    Task AddAsync(TenantAiAdviceSettings settings, CancellationToken cancellationToken = default);
}
