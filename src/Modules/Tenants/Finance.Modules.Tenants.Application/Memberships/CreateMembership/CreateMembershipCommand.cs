using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.Tenants.Application.Memberships.CreateMembership;

public sealed record CreateMembershipCommand(Guid UserId, string Role) : ICommand<Guid>;
