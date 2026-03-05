using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Memberships.GetMemberships;

public sealed record GetMembershipsQuery : IQuery<IReadOnlyList<MembershipDto>>;
