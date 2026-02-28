using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenants.Application.Abstractions.Data;
using Finance.Modules.Tenants.Application.Me;
using Finance.Modules.Tenants.Application.Memberships.CreateMembership;
using Finance.Modules.Tenants.Application.Subscriptions;
using Finance.Modules.Tenants.Application.Tenants.CreateTenant;
using Finance.Modules.Tenants.Application.UserProfiles;
using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Infrastructure.Me;

internal sealed class BootstrapService : IBootstrapService
{
    private const string DefaultTenantName = "Default";
    private const string OwnerRole = "owner";

    private readonly ICurrentUser _currentUser;
    private readonly IUserProfileRepository _userProfileRepository;
    private readonly IMembershipRepository _membershipRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public BootstrapService(
        ICurrentUser currentUser,
        IUserProfileRepository userProfileRepository,
        IMembershipRepository membershipRepository,
        ITenantRepository tenantRepository,
        ISubscriptionRepository subscriptionRepository,
        IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _userProfileRepository = userProfileRepository;
        _membershipRepository = membershipRepository;
        _tenantRepository = tenantRepository;
        _subscriptionRepository = subscriptionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BootstrapResult> BootstrapAsync(CancellationToken cancellationToken = default)
    {
        Guid userId = _currentUser.UserId;
        string? email = _currentUser.Email;

        UserProfile? profile = await _userProfileRepository.GetByUserIdAsync(userId, cancellationToken).ConfigureAwait(false);
        if (profile == null)
        {
            profile = UserProfile.Create(userId, email);
            await _userProfileRepository.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }

        Guid? existingTenantId = await _membershipRepository.GetFirstTenantIdForUserAsync(userId, cancellationToken).ConfigureAwait(false);

        if (existingTenantId.HasValue)
        {
            return await BuildResultAsync(existingTenantId.Value, cancellationToken).ConfigureAwait(false);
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

        return await BuildResultAsync(tenant.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<BootstrapResult> BuildResultAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        Subscription? subscription = await _subscriptionRepository.GetActiveByTenantIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        Plan plan = subscription?.Plan ?? Plan.Free;

        Dictionary<string, bool> featureFlags = new()
        {
            ["Advice"] = plan != Plan.Free,
            ["Import"] = plan == Plan.Business,
            ["Webhooks"] = plan == Plan.Business,
            ["AdvancedProjection"] = plan == Plan.Pro || plan == Plan.Business,
            ["BusinessLedger"] = plan == Plan.Pro || plan == Plan.Business
        };

        return new BootstrapResult(
            tenantId,
            plan.ToString(),
            featureFlags);
    }
}
