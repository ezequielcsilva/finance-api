using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenancy.Application.Abstractions.Data;

namespace Finance.Modules.Tenancy.Application.Memberships.DeleteMembership;

internal sealed class DeleteMembershipHandler(
    IMembershipRepository membershipRepository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant) : ICommandHandler<DeleteMembershipCommand>
{
    public async Task<Result> Handle(DeleteMembershipCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        Domain.Memberships.Membership? membership = await membershipRepository.GetByIdAndTenantAsync(
            request.MembershipId, tenantId, cancellationToken);

        if (membership is null)
        {
            return Result.Failure(Error.NotFound("Membership.NotFound", "Membro não encontrado."));
        }

        if (membership.Role == "tenant-admin")
        {
            int adminCount = await membershipRepository.CountAdminsByTenantAsync(tenantId, cancellationToken);
            if (adminCount <= 1)
            {
                return Result.Failure(Error.Validation(
                    "Membership.LastAdmin",
                    "Não é possível remover o último administrador do tenant."));
            }
        }

        membershipRepository.Remove(membership);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
