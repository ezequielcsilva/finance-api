using Finance.Modules.Tenants.Application.Memberships.CreateMembership;
using Finance.Modules.Tenants.Domain;
using Finance.Modules.Tenants.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Tenants.Infrastructure.Memberships;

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
            .FirstOrDefaultAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
    }

    public async Task<bool> ExistsInTenantAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Memberships
            .IgnoreQueryFilters()
            .AnyAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
    }

    public async Task<Guid?> GetFirstTenantIdForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        Membership? first = await _dbContext.Memberships
            .IgnoreQueryFilters()
            .Where(m => m.UserId == userId)
            .OrderBy(m => m.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);

        return first?.TenantId;
    }

    public async Task AddAsync(Membership membership, CancellationToken cancellationToken = default)
    {
        await _dbContext.Memberships.AddAsync(membership, cancellationToken).ConfigureAwait(false);
    }
}
