using Finance.Common.Application.EventBus;

namespace Finance.Modules.Tenancy.IntegrationEvents;

/// <param name="PlanCode">FREE, PF_PLUS, BUSINESS, BUSINESS_PLUS. Quando Business/BusinessPlus, o Cash cria o ledger PJ.</param>
public sealed record SubscriptionPlanUpgradedIntegrationEvent(Guid TenantId, string PlanCode) : IntegrationEvent;
