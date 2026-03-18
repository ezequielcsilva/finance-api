using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.Memberships;

namespace Finance.Modules.Tenancy.Application.Memberships.CreateMembership;

public sealed class CreateMembershipHandler : ICommandHandler<CreateMembershipCommand, Guid>
{
    private static readonly HashSet<string> ValidRoles = ["tenant-admin", "tenant-user"];

    private readonly IMembershipRepository _membershipRepository;
    private readonly IUserProfileRepository _userProfileRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateMembershipHandler(
        IMembershipRepository membershipRepository,
        IUserProfileRepository userProfileRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _membershipRepository = membershipRepository;
        _userProfileRepository = userProfileRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateMembershipCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        string role = request.Role.Trim().ToLowerInvariant();
        if (!ValidRoles.Contains(role))
        {
            return Result.Failure<Guid>(Error.Validation(
                "Membership.InvalidRole",
                "Role inválida. Use: tenant-admin ou tenant-user."));
        }

        Guid userId;
        if (request.UserId != Guid.Empty)
        {
            userId = request.UserId;
        }
        else if (!string.IsNullOrWhiteSpace(request.Email))
        {
            Domain.UserProfiles.UserProfile? profile = await _userProfileRepository.GetByEmailAsync(request.Email.Trim(), cancellationToken);
            if (profile == null)
            {
                return Result.Failure<Guid>(Error.Validation(
                    "Membership.UserNotFound",
                    "Usuário não encontrado. A pessoa precisa ter uma conta no Conta Clara. Peça para ela fazer o cadastro primeiro."));
            }

            userId = profile.UserId;
        }
        else
        {
            return Result.Failure<Guid>(Error.Validation(
                "Membership.MissingIdentifier",
                "Informe o email ou o userId do usuário a ser convidado."));
        }

        Membership? existingMembership = await _membershipRepository.FindByTenantAndUserAsync(
            tenantId,
            userId,
            cancellationToken);

        if (existingMembership != null)
        {
            return Result.Success(existingMembership.Id);
        }

        var membership = Membership.Create(tenantId, userId, role);

        await _membershipRepository.AddAsync(membership, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(membership.Id);
    }
}
