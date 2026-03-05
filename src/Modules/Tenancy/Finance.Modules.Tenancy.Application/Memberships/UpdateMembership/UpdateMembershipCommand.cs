using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Memberships.UpdateMembership;

public sealed record UpdateMembershipCommand(Guid MembershipId, string Role) : ICommand;
