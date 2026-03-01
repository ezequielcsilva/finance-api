using Finance.Modules.Budgets.Application.CategoryBudgets;
using Finance.Modules.Budgets.Domain.CategoryBudgets;
using Finance.Modules.Budgets.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Budgets.Infrastructure.CategoryBudgets;

internal sealed class CategoryBudgetRepository : ICategoryBudgetRepository
{
    private readonly BudgetsDbContext _dbContext;

    public CategoryBudgetRepository(BudgetsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<CategoryBudget>> GetByPeriodAsync(
        Guid tenantId,
        int year,
        int month,
        Guid? ledgerId,
        CancellationToken cancellationToken = default)
    {
        IQueryable<CategoryBudget> query = _dbContext.CategoryBudgets
            .Where(b => b.TenantId == tenantId && b.PeriodYear == year && b.PeriodMonth == month);

        if (ledgerId.HasValue)
        {
            query = query.Where(b => b.LedgerId == ledgerId);
        }

        return await query.OrderBy(b => b.CategoryId).ToListAsync(cancellationToken);
    }

    public async Task<CategoryBudget?> FindByIdAsync(
        Guid tenantId,
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.CategoryBudgets
            .FirstOrDefaultAsync(b => b.TenantId == tenantId && b.Id == id, cancellationToken);
    }

    public async Task<CategoryBudget?> FindByUniqueKeyAsync(
        Guid tenantId,
        Guid? ledgerId,
        Guid categoryId,
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.CategoryBudgets
            .FirstOrDefaultAsync(b =>
                b.TenantId == tenantId &&
                b.LedgerId == ledgerId &&
                b.CategoryId == categoryId &&
                b.PeriodYear == year &&
                b.PeriodMonth == month,
                cancellationToken);
    }

    public Task AddAsync(CategoryBudget budget, CancellationToken cancellationToken = default)
    {
        _dbContext.CategoryBudgets.Add(budget);
        return Task.CompletedTask;
    }

    public async Task AddOrUpdateAsync(CategoryBudget budget, CancellationToken cancellationToken = default)
    {
        CategoryBudget? existing = await FindByUniqueKeyAsync(
            budget.TenantId,
            budget.LedgerId,
            budget.CategoryId,
            budget.PeriodYear,
            budget.PeriodMonth,
            cancellationToken);

        if (existing is not null)
        {
            existing.Update(budget.Amount, budget.Notes);
        }
        else
        {
            _dbContext.CategoryBudgets.Add(budget);
        }
    }

    public Task DeleteAsync(CategoryBudget budget, CancellationToken cancellationToken = default)
    {
        _dbContext.CategoryBudgets.Remove(budget);
        return Task.CompletedTask;
    }
}
