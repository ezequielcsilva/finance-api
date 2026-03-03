using Finance.Modules.Taxonomy.Application.Categories;
using Finance.Modules.Taxonomy.Domain.Categories;
using Finance.Modules.Taxonomy.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Taxonomy.Infrastructure.Categories;

internal sealed class CategoryRepository : ICategoryRepository
{
    private readonly TaxonomyDbContext _dbContext;

    public CategoryRepository(TaxonomyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Category>> GetAllForTenantAsync(Guid tenantId, bool includeArchived, CancellationToken cancellationToken = default)
    {
        IQueryable<Category> query = _dbContext.Categories.Where(c => c.TenantId == tenantId);
        if (!includeArchived)
        {
            query = query.Where(c => !c.IsArchived);
        }
        return await query.OrderBy(c => c.Type).ThenBy(c => c.Group).ThenBy(c => c.Name).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Category>> GetByTypeAsync(Guid tenantId, CategoryType type, bool includeArchived, CancellationToken cancellationToken = default)
    {
        IQueryable<Category> query = _dbContext.Categories.Where(c => c.TenantId == tenantId && c.Type == type);
        if (!includeArchived)
        {
            query = query.Where(c => !c.IsArchived);
        }
        return await query.OrderBy(c => c.GroupOrder).ThenBy(c => c.SortOrder).ThenBy(c => c.Name).ToListAsync(cancellationToken);
    }

    public async Task<Category?> FindByIdAsync(Guid tenantId, Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Categories
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == categoryId, cancellationToken)
;
    }

    public async Task<Category?> FindByGroupNameAndTypeAsync(Guid tenantId, string group, string name, CategoryType type, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Categories
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Group == group && c.Name == name && c.Type == type, cancellationToken);
    }

    public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        await _dbContext.Categories.AddAsync(category, cancellationToken);
    }
}
