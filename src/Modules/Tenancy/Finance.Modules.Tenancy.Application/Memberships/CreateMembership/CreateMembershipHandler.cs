using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain;

namespace Finance.Modules.Tenancy.Application.Memberships.CreateMembership;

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
        var tenantId = _currentTenant.GetRequiredTenantId();

        var existingMembership = await _membershipRepository.FindByTenantAndUserAsync(
            tenantId,
            request.UserId,
            cancellationToken);

        if (existingMembership != null)
        {
            return Result.Success(existingMembership.Id);
        }

        var membership = Membership.Create(tenantId, request.UserId, request.Role);

        await _membershipRepository.AddAsync(membership, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(membership.Id);
    }
}
