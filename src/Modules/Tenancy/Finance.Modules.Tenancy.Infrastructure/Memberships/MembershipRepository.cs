using Finance.Common.Presentation.Authorization;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.Memberships;
using Finance.Modules.Tenancy.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Tenancy.Infrastructure.Memberships;

internal sealed class MembershipRepository : IMembershipRepository
{
    private readonly TenancyDbContext _dbContext;

    public MembershipRepository(TenancyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Membership?> FindByTenantAndUserAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Memberships
            .FirstOrDefaultAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken);
    }

    public async Task<Membership?> FindByTenantAndUserUnfilteredAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Memberships
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken);
    }

    public async Task<IReadOnlyList<Membership>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Memberships
            .Where(m => m.TenantId == tenantId)
            .OrderBy(m => m.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsInTenantAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Memberships
            .IgnoreQueryFilters()
            .AnyAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken);
    }

    public async Task<Guid?> GetFirstTenantIdForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        Membership? first = await _dbContext.Memberships
            .IgnoreQueryFilters()
            .Where(m => m.UserId == userId)
            .OrderBy(m => m.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        return first?.TenantId;
    }

    public async Task<IReadOnlyList<Membership>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Memberships
            .IgnoreQueryFilters()
            .Where(m => m.UserId == userId)
            .OrderBy(m => m.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Membership membership, CancellationToken cancellationToken = default)
    {
        await _dbContext.Memberships.AddAsync(membership, cancellationToken);
    }

    public async Task<Membership?> GetByIdAndTenantAsync(Guid id, Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Memberships
            .FirstOrDefaultAsync(m => m.Id == id && m.TenantId == tenantId, cancellationToken);
    }

    public async Task<int> CountAdminsByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Memberships
            .CountAsync(m => m.TenantId == tenantId && m.Role == AuthorizationPolicies.RoleTenantAdmin, cancellationToken);
    }

    public void Remove(Membership membership)
    {
        _dbContext.Memberships.Remove(membership);
    }
}
