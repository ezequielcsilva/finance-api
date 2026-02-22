using Finance.Common.Application.EventBus;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenants.Application.Abstractions.Data;
using Finance.Modules.Tenants.Application.Me;
using Finance.Modules.Tenants.Application.Memberships.CreateMembership;
using Finance.Modules.Tenants.Application.Subscriptions;
using Finance.Modules.Tenants.Application.Tenants.CreateTenant;
using Finance.Modules.Tenants.Application.UserProfiles;
using Finance.Modules.Tenants.Domain;
using Finance.Modules.Tenants.IntegrationEvents;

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
    private readonly IEventBus _eventBus;

    public BootstrapService(
        ICurrentUser currentUser,
        IUserProfileRepository userProfileRepository,
        IMembershipRepository membershipRepository,
        ITenantRepository tenantRepository,
        ISubscriptionRepository subscriptionRepository,
        IUnitOfWork unitOfWork,
        IEventBus eventBus)
    {
        _currentUser = currentUser;
        _userProfileRepository = userProfileRepository;
        _membershipRepository = membershipRepository;
        _tenantRepository = tenantRepository;
        _subscriptionRepository = subscriptionRepository;
        _unitOfWork = unitOfWork;
        _eventBus = eventBus;
    }

    public async Task<BootstrapResult> BootstrapAsync(CancellationToken cancellationToken = default)
    {
        Guid userId = _currentUser.UserId;
        string? email = _currentUser.Email;

        UserProfile? profile = await _userProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (profile == null)
        {
            profile = UserProfile.Create(userId, email);
            await _userProfileRepository.AddAsync(profile, cancellationToken);
        }

        Guid? existingTenantId = await _membershipRepository.GetFirstTenantIdForUserAsync(userId, cancellationToken);

        if (existingTenantId.HasValue)
        {
            return await BuildResultAsync(existingTenantId.Value, cancellationToken);
        }

        var tenant = Tenant.Create(DefaultTenantName);
        await _tenantRepository.AddAsync(tenant, cancellationToken);

        var membership = Membership.Create(tenant.Id, userId, OwnerRole);
        await _membershipRepository.AddAsync(membership, cancellationToken);

        var subscription = Subscription.Create(
            tenant.Id,
            Plan.Free,
            SubscriptionStatus.Active);

        await _subscriptionRepository.AddAsync(subscription, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(new TenantCreatedIntegrationEvent(tenant.Id, tenant.Name), cancellationToken);

        return await BuildResultAsync(tenant.Id, cancellationToken);
    }

    private async Task<BootstrapResult> BuildResultAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        Subscription? subscription = await _subscriptionRepository.GetActiveByTenantIdAsync(tenantId, cancellationToken);
        Plan plan = subscription?.Plan ?? Plan.Free;

        Dictionary<string, bool> featureFlags = new()
        {
            ["Advice"] = plan != Plan.Free,
            ["Import"] = plan == Plan.Business,
            ["AdvancedProjection"] = plan == Plan.Pro || plan == Plan.Business
        };

        return new BootstrapResult(
            tenantId,
            plan.ToString(),
            featureFlags);
    }
}
