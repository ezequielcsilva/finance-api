using Finance.Modules.Taxonomy.Domain.Categories;

namespace Finance.Modules.Taxonomy.Application.Categories;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> GetAllForTenantAsync(Guid tenantId, bool includeArchived, CancellationToken cancellationToken = default);
    Task<Category?> FindByIdAsync(Guid tenantId, Guid categoryId, CancellationToken cancellationToken = default);
    Task<Category?> FindByGroupNameAsync(Guid tenantId, string group, string name, CancellationToken cancellationToken = default);
    Task AddAsync(Category category, CancellationToken cancellationToken = default);
}
