using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.TransferPlans;

public interface ITransferPlanRepository
{
    Task AddAsync(TransferPlan transferPlan, CancellationToken cancellationToken = default);
    Task<TransferPlan?> FindByIdAsync(Guid tenantId, Guid transferPlanId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TransferPlan>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TransferPlan>> GetEnabledByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    void Remove(TransferPlan transferPlan);
}
