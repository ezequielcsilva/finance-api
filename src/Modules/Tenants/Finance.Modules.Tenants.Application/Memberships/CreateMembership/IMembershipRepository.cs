using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Application.Memberships.CreateMembership;

public interface IMembershipRepository
{
    Task<Membership?> FindByTenantAndUserAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default);

    Task<bool> ExistsInTenantAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default);

    Task<Guid?> GetFirstTenantIdForUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task AddAsync(Membership membership, CancellationToken cancellationToken = default);
}
