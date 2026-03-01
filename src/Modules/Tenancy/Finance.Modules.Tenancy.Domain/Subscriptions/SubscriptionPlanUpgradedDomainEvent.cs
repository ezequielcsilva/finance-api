using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Domain.Subscriptions;

public sealed record SubscriptionPlanUpgradedDomainEvent(Guid TenantId, Guid NewPlanId) : DomainEvent;
