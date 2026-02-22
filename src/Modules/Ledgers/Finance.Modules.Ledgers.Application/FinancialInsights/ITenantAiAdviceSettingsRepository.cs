using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.FinancialInsights;

public interface ITenantAiAdviceSettingsRepository
{
    Task<TenantAiAdviceSettings?> FindByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);

    Task AddAsync(TenantAiAdviceSettings settings, CancellationToken cancellationToken = default);
}
