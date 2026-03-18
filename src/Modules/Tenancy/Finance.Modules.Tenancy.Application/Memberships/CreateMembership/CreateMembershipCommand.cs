using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Application.Memberships.CreateMembership;

public sealed record CreateMembershipCommand(Guid UserId, string? Email, string Role) : ICommand<Guid>;
