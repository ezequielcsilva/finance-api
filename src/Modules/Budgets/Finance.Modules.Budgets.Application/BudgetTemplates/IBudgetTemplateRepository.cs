using Finance.Modules.Budgets.Domain.BudgetTemplates;

namespace Finance.Modules.Budgets.Application.BudgetTemplates;

public interface IBudgetTemplateRepository
{
    Task<IReadOnlyList<BudgetTemplate>> GetByTenantAsync(
        Guid tenantId,
        Guid? ledgerId,
        bool? activeOnly,
        CancellationToken cancellationToken = default);

    Task<BudgetTemplate?> FindByIdAsync(
        Guid tenantId,
        Guid id,
        CancellationToken cancellationToken = default);

    Task AddAsync(BudgetTemplate template, CancellationToken cancellationToken = default);
}
