using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.Tenants;
using Finance.Modules.Tenancy.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Tenancy.Infrastructure.Tenants;

internal sealed class TenantRepository : ITenantRepository
{
    private readonly TenancyDbContext _dbContext;

    public TenantRepository(TenancyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Tenant tenant, CancellationToken cancellationToken = default)
    {
        await _dbContext.Tenants.AddAsync(tenant, cancellationToken);
    }

    public async Task<Tenant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tenants
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyDictionary<Guid, Tenant>> GetByIdsAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return new Dictionary<Guid, Tenant>();
        }

        var tenants = await _dbContext.Tenants
            .Where(t => ids.Contains(t.Id))
            .ToListAsync(cancellationToken);

        return tenants.ToDictionary(t => t.Id);
    }

    public async Task<IReadOnlyList<Tenant>> GetAllAsync(int skip, int take, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tenants
            .OrderBy(t => t.CreatedAtUtc)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tenants.CountAsync(cancellationToken);
    }
}
