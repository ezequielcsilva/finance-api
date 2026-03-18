using Finance.Modules.Tenancy.Domain.Memberships;

namespace Finance.Modules.Tenancy.Application.Abstractions.Data;

public interface IMembershipRepository
{
    Task<Membership?> FindByTenantAndUserAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds membership without tenant query filter. Use when tenant context is not set (e.g. bootstrap).
    /// </summary>
    Task<Membership?> FindByTenantAndUserUnfilteredAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Membership>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken = default);

    Task<bool> ExistsInTenantAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default);

    Task<Guid?> GetFirstTenantIdForUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Membership>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task AddAsync(Membership membership, CancellationToken cancellationToken = default);

    Task<Membership?> GetByIdAndTenantAsync(Guid id, Guid tenantId, CancellationToken cancellationToken = default);

    Task<int> CountAdminsByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);

    void Remove(Membership membership);
}
