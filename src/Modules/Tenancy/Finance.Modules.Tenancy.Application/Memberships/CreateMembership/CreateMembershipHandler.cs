using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain;

namespace Finance.Modules.Tenancy.Application.Memberships.CreateMembership;

public sealed class CreateMembershipHandler : ICreateMembershipHandler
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

    public async Task<Result<Guid>> Handle(CreateMembershipCommand command, CancellationToken cancellationToken)
    {
        var tenantId = _currentTenant.GetRequiredTenantId();

        var existingMembership = await _membershipRepository.FindByTenantAndUserAsync(
            tenantId,
            command.UserId,
            cancellationToken);

        if (existingMembership != null)
        {
            return Result.Success(existingMembership.Id);
        }

        var membership = Membership.Create(tenantId, command.UserId, command.Role);

        await _membershipRepository.AddAsync(membership, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(membership.Id);
    }
}
