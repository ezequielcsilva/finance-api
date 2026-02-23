using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.CategoryBudgets;

public interface ICategoryBudgetRepository
{
    Task AddAsync(CategoryBudget categoryBudget, CancellationToken cancellationToken = default);
    Task<CategoryBudget?> FindByIdAsync(Guid tenantId, Guid categoryBudgetId, CancellationToken cancellationToken = default);
    Task<CategoryBudget?> FindByCategoryYearMonthAsync(Guid tenantId, Guid categoryId, int year, int month, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CategoryBudget>> GetByTenantYearMonthAsync(Guid tenantId, int year, int month, CancellationToken cancellationToken = default);
}
