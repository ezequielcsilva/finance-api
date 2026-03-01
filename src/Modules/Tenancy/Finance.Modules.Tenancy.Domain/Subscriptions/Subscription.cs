using Finance.Common.Domain;
using Finance.Modules.Tenancy.Domain.Plans;
using Finance.Modules.Tenancy.Domain.Subscriptions;

namespace Finance.Modules.Tenancy.Domain.Subscriptions;

public sealed class Subscription : Entity, ITenantEntity
{
    private Subscription()
    {
    }

    private Subscription(
        Guid id,
        Guid tenantId,
        Guid planId,
        SubscriptionStatus status,
        DateTime startedAtUtc,
        DateTime? expiresAtUtc,
        string? stripeCustomerId,
        string? stripeSubscriptionId,
        DateTime? currentPeriodStartUtc,
        DateTime? currentPeriodEndUtc,
        bool cancelAtPeriodEnd)
    {
        Id = id;
        TenantId = tenantId;
        PlanId = planId;
        Status = status;
        StartedAtUtc = startedAtUtc;
        ExpiresAtUtc = expiresAtUtc;
        StripeCustomerId = stripeCustomerId;
        StripeSubscriptionId = stripeSubscriptionId;
        CurrentPeriodStartUtc = currentPeriodStartUtc;
        CurrentPeriodEndUtc = currentPeriodEndUtc;
        CancelAtPeriodEnd = cancelAtPeriodEnd;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid PlanId { get; private set; }
    public SubscriptionStatus Status { get; private set; }
    public DateTime StartedAtUtc { get; private set; }
    public DateTime? ExpiresAtUtc { get; private set; }

    // Stripe
    public string? StripeCustomerId { get; private set; }
    public string? StripeSubscriptionId { get; private set; }
    public DateTime? CurrentPeriodStartUtc { get; private set; }
    public DateTime? CurrentPeriodEndUtc { get; private set; }
    public bool CancelAtPeriodEnd { get; private set; }

    public static Subscription Create(Guid tenantId, Guid planId, SubscriptionStatus status, DateTime? expiresAtUtc = null)
    {
        return new Subscription(
            Guid.NewGuid(),
            tenantId,
            planId,
            status,
            DateTime.UtcNow,
            expiresAtUtc,
            null,
            null,
            null,
            null,
            false);
    }

    public void UpgradePlan(Guid newPlanId)
    {
        if (PlanId == newPlanId)
        {
            return;
        }

        PlanId = newPlanId;
        Raise(new SubscriptionPlanUpgradedDomainEvent(TenantId, newPlanId));
    }

    public void UpdateFromStripe(
        string? stripeCustomerId,
        string? stripeSubscriptionId,
        DateTime? currentPeriodStartUtc,
        DateTime? currentPeriodEndUtc,
        bool cancelAtPeriodEnd)
    {
        if (stripeCustomerId is not null)
        {
            StripeCustomerId = stripeCustomerId;
        }

        if (stripeSubscriptionId is not null)
        {
            StripeSubscriptionId = stripeSubscriptionId;
        }

        if (currentPeriodStartUtc.HasValue)
        {
            CurrentPeriodStartUtc = currentPeriodStartUtc;
        }

        if (currentPeriodEndUtc.HasValue)
        {
            CurrentPeriodEndUtc = currentPeriodEndUtc;
        }

        CancelAtPeriodEnd = cancelAtPeriodEnd;
    }

    public void SetStatus(SubscriptionStatus status) => Status = status;
}
