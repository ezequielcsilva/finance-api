using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenants.Application.Abstractions.Data;
using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Application.Memberships.CreateMembership;

public sealed class CreateMembershipHandler : ICommandHandler<CreateMembershipCommand, Guid>
{
    private readonly IMembershipRepository _membershipRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateMembershipHandler(IMembershipRepository membershipRepository, IUnitOfWork unitOfWork, ICurrentTenant currentTenant)
    {
        _membershipRepository = membershipRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateMembershipCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Membership? existingMembership = await _membershipRepository.FindByTenantAndUserAsync(
            tenantId,
            request.UserId,
            cancellationToken).ConfigureAwait(false);

        if (existingMembership != null)
        {
            return Result.Success(existingMembership.Id);
        }

        var membership = Membership.Create(tenantId, request.UserId, request.Role);

        await _membershipRepository.AddAsync(membership, cancellationToken).ConfigureAwait(false);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success(membership.Id);
    }
}
