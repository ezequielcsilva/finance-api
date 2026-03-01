using Finance.Modules.Taxonomy.Domain.Tags;

namespace Finance.Modules.Taxonomy.Application.Tags;

public interface ITagRepository
{
    Task<IReadOnlyList<Tag>> GetAllForTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<Tag?> FindByIdAsync(Guid tenantId, Guid tagId, CancellationToken cancellationToken = default);
    Task<Tag?> FindByNameAsync(Guid tenantId, string name, CancellationToken cancellationToken = default);
    Task AddAsync(Tag tag, CancellationToken cancellationToken = default);
}
