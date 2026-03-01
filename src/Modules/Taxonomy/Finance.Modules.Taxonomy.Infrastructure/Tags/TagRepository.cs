using Finance.Modules.Taxonomy.Application.Tags;
using Finance.Modules.Taxonomy.Domain.Tags;
using Finance.Modules.Taxonomy.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Taxonomy.Infrastructure.Tags;

internal sealed class TagRepository : ITagRepository
{
    private readonly TaxonomyDbContext _dbContext;

    public TagRepository(TaxonomyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Tag>> GetAllForTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tags
            .Where(t => t.TenantId == tenantId)
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken)
;
    }

    public async Task<Tag?> FindByIdAsync(Guid tenantId, Guid tagId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tags
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == tagId, cancellationToken)
;
    }

    public async Task<Tag?> FindByNameAsync(Guid tenantId, string name, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tags
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Name == name, cancellationToken)
;
    }

    public async Task AddAsync(Tag tag, CancellationToken cancellationToken = default)
    {
        await _dbContext.Tags.AddAsync(tag, cancellationToken);
    }
}
