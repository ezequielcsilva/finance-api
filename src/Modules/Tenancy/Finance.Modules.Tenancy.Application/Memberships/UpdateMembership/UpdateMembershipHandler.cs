using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenancy.Application.Abstractions.Data;

namespace Finance.Modules.Tenancy.Application.Memberships.UpdateMembership;

internal sealed class UpdateMembershipHandler(
    IMembershipRepository membershipRepository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant) : ICommandHandler<UpdateMembershipCommand>
{
    private static readonly HashSet<string> ValidRoles = ["tenant-admin", "tenant-user"];

    public async Task<Result> Handle(UpdateMembershipCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        string role = request.Role.Trim().ToLowerInvariant();
        if (!ValidRoles.Contains(role))
        {
            return Result.Failure(Error.Validation(
                "Membership.InvalidRole",
                "Role inválida. Use: tenant-admin ou tenant-user."));
        }

        Domain.Memberships.Membership? membership = await membershipRepository.GetByIdAndTenantAsync(
            request.MembershipId, tenantId, cancellationToken);

        if (membership is null)
        {
            return Result.Failure(Error.NotFound("Membership.NotFound", "Membro não encontrado."));
        }

        if (membership.Role == "tenant-admin" && role == "tenant-user")
        {
            int adminCount = await membershipRepository.CountAdminsByTenantAsync(tenantId, cancellationToken);
            if (adminCount <= 1)
            {
                return Result.Failure(Error.Validation(
                    "Membership.LastAdmin",
                    "Não é possível rebaixar o último administrador. Promova outro membro antes."));
            }
        }

        membership.ChangeRole(role);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
