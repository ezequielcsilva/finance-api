using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenancy.Application.Abstractions.Data;

namespace Finance.Modules.Tenancy.Application.Memberships.GetMemberships;

internal sealed class GetMembershipsHandler(
    IMembershipRepository membershipRepository,
    IUserProfileRepository userProfileRepository,
    ICurrentTenant currentTenant) : IQueryHandler<GetMembershipsQuery, IReadOnlyList<MembershipDto>>
{
    public async Task<Result<IReadOnlyList<MembershipDto>>> Handle(
        GetMembershipsQuery request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        IReadOnlyList<Domain.Memberships.Membership> memberships = await membershipRepository.GetByTenantIdAsync(tenantId, cancellationToken);

        if (memberships.Count == 0)
        {
            return Result.Success<IReadOnlyList<MembershipDto>>(Array.Empty<MembershipDto>());
        }

        var userIds = memberships.Select(m => m.UserId).Distinct().ToList();
        IReadOnlyDictionary<Guid, Domain.UserProfiles.UserProfile> profilesByUserId = await userProfileRepository.GetByUserIdsAsync(userIds, cancellationToken);

        IReadOnlyList<MembershipDto> result = memberships
            .Select(m =>
            {
                string? email = profilesByUserId.TryGetValue(m.UserId, out Domain.UserProfiles.UserProfile? profile) ? profile.Email : null;
                return new MembershipDto(m.Id, m.UserId, email, m.Role, m.CreatedAtUtc);
            })
            .ToList();
        return Result.Success(result);
    }
}
