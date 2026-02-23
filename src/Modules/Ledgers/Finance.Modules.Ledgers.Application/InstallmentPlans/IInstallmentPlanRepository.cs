using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans;

public interface IInstallmentPlanRepository
{
    Task AddAsync(InstallmentPlan installmentPlan, CancellationToken cancellationToken = default);
    Task<InstallmentPlan?> FindByIdAsync(Guid tenantId, Guid installmentPlanId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InstallmentPlan>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
