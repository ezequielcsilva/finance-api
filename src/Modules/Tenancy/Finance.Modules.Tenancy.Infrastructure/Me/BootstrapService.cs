using Finance.Common.Application.Tenancy;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Application.Entitlements;
using Finance.Modules.Tenancy.Application.Me;
using Finance.Modules.Tenancy.Application.Memberships.CreateMembership;
using Finance.Modules.Tenancy.Application.Plans;
using Finance.Modules.Tenancy.Application.Subscriptions;
using Finance.Modules.Tenancy.Application.Tenants.CreateTenant;
using Finance.Modules.Tenancy.Application.UserProfiles;
using Finance.Modules.Tenancy.Domain.Memberships;
using Finance.Modules.Tenancy.Domain.Plans;
using Finance.Modules.Tenancy.Domain.Subscriptions;
using Finance.Modules.Tenancy.Domain.Tenants;
using Finance.Modules.Tenancy.Domain.UserProfiles;

namespace Finance.Modules.Tenancy.Infrastructure.Me;

internal sealed class BootstrapService : IBootstrapService
{
    private const string DefaultTenantName = "Default";
    private const string OwnerRole = "owner";

    private readonly ICurrentUser _currentUser;
    private readonly IUserProfileRepository _userProfileRepository;
    private readonly IMembershipRepository _membershipRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IPlanRepository _planRepository;
    private readonly IEntitlementsProvider _entitlementsProvider;
    private readonly IUnitOfWork _unitOfWork;

    public BootstrapService(
        ICurrentUser currentUser,
        IUserProfileRepository userProfileRepository,
        IMembershipRepository membershipRepository,
        ITenantRepository tenantRepository,
        ISubscriptionRepository subscriptionRepository,
        IPlanRepository planRepository,
        IEntitlementsProvider entitlementsProvider,
        IUnitOfWork unitOfWork)
    {
        _currentUser = currentUser;
        _userProfileRepository = userProfileRepository;
        _membershipRepository = membershipRepository;
        _tenantRepository = tenantRepository;
        _subscriptionRepository = subscriptionRepository;
        _planRepository = planRepository;
        _entitlementsProvider = entitlementsProvider;
        _unitOfWork = unitOfWork;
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

        return await BuildResultAsync(tenant.Id, cancellationToken);
    }

    private async Task<BootstrapResult> BuildResultAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        Membership? membership = await _membershipRepository.FindByTenantAndUserUnfilteredAsync(
            tenantId,
            _currentUser.UserId,
            cancellationToken);

        string role = membership?.Role ?? OwnerRole;

        EntitlementsResult? entitlements = await _entitlementsProvider.GetEntitlementsAsync(tenantId, cancellationToken);
        if (entitlements is null)
        {
            return new BootstrapResult(tenantId, PlanCodes.Free, role, new Dictionary<string, bool>());
        }

        return new BootstrapResult(tenantId, entitlements.PlanCode, role, entitlements.FeatureFlags);
    }
}
