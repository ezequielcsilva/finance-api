using Finance.Common.Domain;

namespace Finance.Modules.Tenants.Domain.Subscriptions;

public sealed record SubscriptionPlanUpgradedDomainEvent(Guid TenantId, Plan NewPlan) : DomainEvent;
