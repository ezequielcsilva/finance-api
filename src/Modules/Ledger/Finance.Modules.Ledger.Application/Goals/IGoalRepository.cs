using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.Goals;

public interface IGoalRepository
{
    Task AddAsync(Goal goal, CancellationToken cancellationToken = default);

    Task<Goal?> FindByIdAsync(Guid tenantId, Guid goalId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Goal>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
