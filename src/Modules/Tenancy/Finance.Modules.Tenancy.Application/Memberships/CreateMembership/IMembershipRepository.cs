using Finance.Modules.Tenancy.Domain;

namespace Finance.Modules.Tenancy.Application.Memberships.CreateMembership;

public interface IMembershipRepository
{
    Task<Membership?> FindByTenantAndUserAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default);

    Task AddAsync(Membership membership, CancellationToken cancellationToken = default);
}
