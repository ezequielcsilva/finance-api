using Finance.Modules.Tenants.Application.Abstractions.Data;
using Finance.Modules.Tenants.Application.CreateTenantForNewUser;
using Finance.Modules.Tenants.Application.Memberships.CreateMembership;
using Finance.Modules.Tenants.Application.Subscriptions;
using Finance.Modules.Tenants.Application.Tenants.CreateTenant;
using Finance.Modules.Tenants.Application.UserProfiles;
using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Infrastructure.CreateTenantForNewUser;

internal sealed class CreateTenantForNewUserService : ICreateTenantForNewUserService
{
    private const string DefaultTenantName = "Default";
    private const string OwnerRole = "owner";

    private readonly IUserProfileRepository _userProfileRepository;
    private readonly IMembershipRepository _membershipRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTenantForNewUserService(
        IUserProfileRepository userProfileRepository,
        IMembershipRepository membershipRepository,
        ITenantRepository tenantRepository,
        ISubscriptionRepository subscriptionRepository,
        IUnitOfWork unitOfWork)
    {
        _userProfileRepository = userProfileRepository;
        _membershipRepository = membershipRepository;
        _tenantRepository = tenantRepository;
        _subscriptionRepository = subscriptionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task CreateAsync(Guid userId, string email, CancellationToken cancellationToken = default)
    {
        UserProfile? profile = await _userProfileRepository.GetByUserIdAsync(userId, cancellationToken).ConfigureAwait(false);
        if (profile == null)
        {
            profile = UserProfile.Create(userId, email);
            await _userProfileRepository.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }

        Guid? existingTenantId = await _membershipRepository.GetFirstTenantIdForUserAsync(userId, cancellationToken).ConfigureAwait(false);
        if (existingTenantId.HasValue)
        {
            return; // Já possui tenant (idempotente)
        }

        var tenant = Tenant.Create(DefaultTenantName);
        await _tenantRepository.AddAsync(tenant, cancellationToken).ConfigureAwait(false);

        var membership = Membership.Create(tenant.Id, userId, OwnerRole);
        await _membershipRepository.AddAsync(membership, cancellationToken).ConfigureAwait(false);

        var subscription = Subscription.Create(
            tenant.Id,
            Plan.Free,
            SubscriptionStatus.Active);

        await _subscriptionRepository.AddAsync(subscription, cancellationToken).ConfigureAwait(false);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
