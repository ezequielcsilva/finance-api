using Finance.Modules.Budgets.Domain.CategoryBudgets;

namespace Finance.Modules.Budgets.Application.CategoryBudgets;

public interface ICategoryBudgetRepository
{
    Task<IReadOnlyList<CategoryBudget>> GetByPeriodAsync(
        Guid tenantId,
        int year,
        int month,
        Guid? ledgerId,
        CancellationToken cancellationToken = default);

    Task<CategoryBudget?> FindByIdAsync(
        Guid tenantId,
        Guid id,
        CancellationToken cancellationToken = default);

    Task<CategoryBudget?> FindByUniqueKeyAsync(
        Guid tenantId,
        Guid? ledgerId,
        Guid categoryId,
        int year,
        int month,
        CancellationToken cancellationToken = default);

    Task AddAsync(CategoryBudget budget, CancellationToken cancellationToken = default);

    Task AddOrUpdateAsync(CategoryBudget budget, CancellationToken cancellationToken = default);

    Task DeleteAsync(CategoryBudget budget, CancellationToken cancellationToken = default);
}
