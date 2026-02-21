using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Application.Memberships.CreateMembership;

public interface ICreateMembershipHandler
{
    Task<Result<Guid>> Handle(CreateMembershipCommand command, CancellationToken cancellationToken);
}
