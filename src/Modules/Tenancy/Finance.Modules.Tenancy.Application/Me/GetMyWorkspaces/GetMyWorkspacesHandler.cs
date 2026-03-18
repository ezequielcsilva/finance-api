using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Application.Entitlements;

namespace Finance.Modules.Tenancy.Application.Me.GetMyWorkspaces;

internal sealed class GetMyWorkspacesHandler(
    ICurrentUser currentUser,
    IMembershipRepository membershipRepository,
    ITenantRepository tenantRepository,
    IEntitlementsProvider entitlementsProvider) : IQueryHandler<GetMyWorkspacesQuery, IReadOnlyList<WorkspaceDto>>
{
    public async Task<Result<IReadOnlyList<WorkspaceDto>>> Handle(
        GetMyWorkspacesQuery request,
        CancellationToken cancellationToken)
    {
        Guid userId = currentUser.UserId;
        IReadOnlyList<Domain.Memberships.Membership> memberships = await membershipRepository.GetByUserIdAsync(userId, cancellationToken);

        if (memberships.Count == 0)
        {
            return Result.Success<IReadOnlyList<WorkspaceDto>>(Array.Empty<WorkspaceDto>());
        }

        var tenantIds = memberships.Select(m => m.TenantId).Distinct().ToList();
        IReadOnlyDictionary<Guid, Domain.Tenants.Tenant> tenantsById = await tenantRepository.GetByIdsAsync(tenantIds, cancellationToken);

        var results = new List<WorkspaceDto>();
        foreach (Domain.Memberships.Membership m in memberships)
        {
            if (!tenantsById.TryGetValue(m.TenantId, out Domain.Tenants.Tenant? tenant))
            {
                continue;
            }

            EntitlementsResult? entitlements = await entitlementsProvider.GetEntitlementsAsync(m.TenantId, cancellationToken);
            string plan = entitlements?.PlanCode ?? "FREE";

            results.Add(new WorkspaceDto(m.TenantId, tenant.Name, m.Role, plan));
        }

        return Result.Success<IReadOnlyList<WorkspaceDto>>(results);
    }
}
