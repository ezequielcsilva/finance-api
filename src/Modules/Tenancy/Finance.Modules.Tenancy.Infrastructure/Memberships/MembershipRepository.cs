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

    public async Task AddAsync(Membership membership, CancellationToken cancellationToken = default)
    {
        await _dbContext.Memberships.AddAsync(membership, cancellationToken);
    }
}
