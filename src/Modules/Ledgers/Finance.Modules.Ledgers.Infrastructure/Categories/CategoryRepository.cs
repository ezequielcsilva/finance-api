using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.Categories;

internal sealed class CategoryRepository : ICategoryRepository
{
    private readonly LedgerDbContext _dbContext;

    public CategoryRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Category>> GetAllForTenantAsync(Guid tenantId, bool includeArchived, CancellationToken cancellationToken = default)
    {
        IQueryable<Category> query = _dbContext.Categories
            .Where(c => c.TenantId == tenantId);

        if (!includeArchived)
        {
            query = query.Where(c => !c.IsArchived);
        }

        return await query
            .OrderBy(c => c.Group)
            .ThenBy(c => c.Name)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<Category?> FindByIdAsync(Guid tenantId, Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Categories
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == categoryId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<Category?> FindByGroupNameAsync(Guid tenantId, string group, string name, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Categories
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Group == group && c.Name == name, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        await _dbContext.Categories.AddAsync(category, cancellationToken).ConfigureAwait(false);
    }
}
