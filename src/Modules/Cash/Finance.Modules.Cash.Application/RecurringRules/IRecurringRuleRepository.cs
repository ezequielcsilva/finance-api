using Finance.Modules.Cash.Domain.Recurring;

namespace Finance.Modules.Cash.Application.RecurringRules;

public interface IRecurringRuleRepository
{
    Task AddAsync(RecurringRule rule, CancellationToken cancellationToken = default);
    Task<RecurringRule?> FindByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RecurringRule>> GetDueRulesAsync(DateTime upToUtc, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RecurringRule>> GetByTenantAsync(Guid tenantId, Guid? accountId, Guid? creditCardId, bool includeInactive, CancellationToken cancellationToken = default);

    /// <summary>Regras ativas do tenant para projeção de saldo.</summary>
    Task<IReadOnlyList<RecurringRule>> GetActiveForProjectionAsync(Guid tenantId, CancellationToken cancellationToken = default);
}
