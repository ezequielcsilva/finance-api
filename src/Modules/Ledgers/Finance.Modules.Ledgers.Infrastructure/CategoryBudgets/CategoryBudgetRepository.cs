using Finance.Modules.Ledgers.Application.CategoryBudgets;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.CategoryBudgets;

internal sealed class CategoryBudgetRepository : ICategoryBudgetRepository
{
    private readonly LedgerDbContext _dbContext;

    public CategoryBudgetRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(CategoryBudget categoryBudget, CancellationToken cancellationToken = default)
    {
        await _dbContext.CategoryBudgets.AddAsync(categoryBudget, cancellationToken).ConfigureAwait(false);
    }

    public async Task<CategoryBudget?> FindByIdAsync(Guid tenantId, Guid categoryBudgetId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.CategoryBudgets
            .FirstOrDefaultAsync(b => b.TenantId == tenantId && b.Id == categoryBudgetId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<CategoryBudget?> FindByCategoryYearMonthAsync(Guid tenantId, Guid categoryId, int year, int month, CancellationToken cancellationToken = default)
    {
        return await _dbContext.CategoryBudgets
            .FirstOrDefaultAsync(b => b.TenantId == tenantId && b.CategoryId == categoryId && b.Year == year && b.Month == month, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<CategoryBudget>> GetByTenantYearMonthAsync(Guid tenantId, int year, int month, CancellationToken cancellationToken = default)
    {
        return await _dbContext.CategoryBudgets
            .Where(b => b.TenantId == tenantId && b.Year == year && b.Month == month)
            .OrderBy(b => b.CategoryId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
