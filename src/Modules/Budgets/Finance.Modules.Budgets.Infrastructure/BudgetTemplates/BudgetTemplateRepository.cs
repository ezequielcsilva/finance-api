using Finance.Modules.Budgets.Application.BudgetTemplates;
using Finance.Modules.Budgets.Domain.BudgetTemplates;
using Finance.Modules.Budgets.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Budgets.Infrastructure.BudgetTemplates;

internal sealed class BudgetTemplateRepository : IBudgetTemplateRepository
{
    private readonly BudgetsDbContext _dbContext;

    public BudgetTemplateRepository(BudgetsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<BudgetTemplate>> GetByTenantAsync(
        Guid tenantId,
        Guid? ledgerId,
        bool? activeOnly,
        CancellationToken cancellationToken = default)
    {
        IQueryable<BudgetTemplate> query = _dbContext.BudgetTemplates
            .Where(t => t.TenantId == tenantId);

        if (ledgerId.HasValue)
        {
            query = query.Where(t => t.LedgerId == ledgerId);
        }

        if (activeOnly == true)
        {
            query = query.Where(t => t.IsActive);
        }

        return await query.OrderBy(t => t.CategoryId).ToListAsync(cancellationToken);
    }

    public async Task<BudgetTemplate?> FindByIdAsync(
        Guid tenantId,
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.BudgetTemplates
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == id, cancellationToken);
    }

    public Task AddAsync(BudgetTemplate template, CancellationToken cancellationToken = default)
    {
        _dbContext.BudgetTemplates.Add(template);
        return Task.CompletedTask;
    }
}
