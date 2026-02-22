using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.FinancialInsights;

public interface IAiAdviceLogRepository
{
    Task AddAsync(AiAdviceLog log, CancellationToken cancellationToken = default);

    Task<AiAdviceLog?> GetLatestByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
