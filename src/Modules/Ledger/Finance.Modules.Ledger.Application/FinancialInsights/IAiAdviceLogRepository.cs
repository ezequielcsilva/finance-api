using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.FinancialInsights;

public interface IAiAdviceLogRepository
{
    Task AddAsync(AiAdviceLog log, CancellationToken cancellationToken = default);

    Task<AiAdviceLog?> GetLatestByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
