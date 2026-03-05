using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Memberships.DeleteMembership;

public sealed record DeleteMembershipCommand(Guid MembershipId) : ICommand;
