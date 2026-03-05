using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenancy.Application.Abstractions.Data;

namespace Finance.Modules.Tenancy.Application.Memberships.GetMemberships;

internal sealed class GetMembershipsHandler(
    IMembershipRepository membershipRepository,
    ICurrentTenant currentTenant) : IQueryHandler<GetMembershipsQuery, IReadOnlyList<MembershipDto>>
{
    public async Task<Result<IReadOnlyList<MembershipDto>>> Handle(
        GetMembershipsQuery request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        IReadOnlyList<Domain.Memberships.Membership> memberships = await membershipRepository.GetByTenantIdAsync(tenantId, cancellationToken);
        IReadOnlyList<MembershipDto> result = memberships
            .Select(m => new MembershipDto(m.Id, m.UserId, m.Role, m.CreatedAtUtc))
            .ToList()
            .AsReadOnly();
        return Result.Success(result);
    }
}
