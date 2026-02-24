using Finance.Common.Domain;
using Finance.Modules.Tenants.Domain.Subscriptions;

namespace Finance.Modules.Tenants.Domain;

public sealed class Subscription : Entity, ITenantEntity
{
    private Subscription()
    {
    }

    private Subscription(Guid id, Guid tenantId, Plan plan, SubscriptionStatus status, DateTime startedAtUtc, DateTime? expiresAtUtc)
    {
        Id = id;
        TenantId = tenantId;
        Plan = plan;
        Status = status;
        StartedAtUtc = startedAtUtc;
        ExpiresAtUtc = expiresAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Plan Plan { get; private set; }

    public SubscriptionStatus Status { get; private set; }

    public DateTime StartedAtUtc { get; private set; }

    public DateTime? ExpiresAtUtc { get; private set; }

    public static Subscription Create(Guid tenantId, Plan plan, SubscriptionStatus status, DateTime? expiresAtUtc = null)
    {
        return new Subscription(
            Guid.NewGuid(),
            tenantId,
            plan,
            status,
            DateTime.UtcNow,
            expiresAtUtc);
    }

    /// <summary>
    /// Atualiza o plano da assinatura (ex.: upgrade Free → Pro/Business).
    /// Dispara SubscriptionPlanUpgradedDomainEvent para criação do ledger PJ quando aplicável.
    /// </summary>
    public void UpgradePlan(Plan newPlan)
    {
        if (Plan == newPlan)
        {
            return;
        }

        Plan = newPlan;
        Raise(new SubscriptionPlanUpgradedDomainEvent(TenantId, newPlan));
    }
}
