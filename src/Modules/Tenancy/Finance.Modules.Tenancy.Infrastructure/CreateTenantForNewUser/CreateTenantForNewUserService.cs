using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Application.CreateTenantForNewUser;
using Finance.Modules.Tenancy.Domain.Memberships;
using Finance.Modules.Tenancy.Domain.Plans;
using Finance.Modules.Tenancy.Domain.Subscriptions;
using Finance.Modules.Tenancy.Domain.Tenants;
using Finance.Modules.Tenancy.Domain.UserProfiles;

namespace Finance.Modules.Tenancy.Infrastructure.CreateTenantForNewUser;

internal sealed class CreateTenantForNewUserService : ICreateTenantForNewUserService
{
    private const string DefaultTenantName = "Default";
    private const string OwnerRole = "owner";

    private readonly IUserProfileRepository _userProfileRepository;
    private readonly IMembershipRepository _membershipRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IPlanRepository _planRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTenantForNewUserService(
        IUserProfileRepository userProfileRepository,
        IMembershipRepository membershipRepository,
        ITenantRepository tenantRepository,
        ISubscriptionRepository subscriptionRepository,
        IPlanRepository planRepository,
        IUnitOfWork unitOfWork)
    {
        _userProfileRepository = userProfileRepository;
        _membershipRepository = membershipRepository;
        _tenantRepository = tenantRepository;
        _subscriptionRepository = subscriptionRepository;
        _planRepository = planRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task CreateAsync(Guid userId, string email, CancellationToken cancellationToken = default)
    {
        UserProfile? profile = await _userProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (profile == null)
        {
            profile = UserProfile.Create(userId, email);
            await _userProfileRepository.AddAsync(profile, cancellationToken);
        }

        Guid? existingTenantId = await _membershipRepository.GetFirstTenantIdForUserAsync(userId, cancellationToken);
        if (existingTenantId.HasValue)
        {
            return; // Já possui tenant (idempotente)
        }

        Plan? freePlan = await _planRepository.GetByCodeAsync(PlanCodes.Free, cancellationToken);
        if (freePlan is null)
        {
            throw new InvalidOperationException("FREE plan not found. Ensure database is seeded.");
        }

        var tenant = Tenant.Create(DefaultTenantName);
        await _tenantRepository.AddAsync(tenant, cancellationToken);

        var membership = Membership.Create(tenant.Id, userId, OwnerRole);
        await _membershipRepository.AddAsync(membership, cancellationToken);

        var subscription = Subscription.Create(tenant.Id, freePlan.Id, SubscriptionStatus.Active);
        await _subscriptionRepository.AddAsync(subscription, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
