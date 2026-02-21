using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.TransferPlans;

public interface ITransferPlanRepository
{
    Task AddAsync(TransferPlan transferPlan, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TransferPlan>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TransferPlan>> GetEnabledByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
