using Finance.Common.Application.EventBus;

namespace Finance.Modules.Tenancy.IntegrationEvents;

/// <param name="PlanCode">FREE, PF_PLUS, BUSINESS, BUSINESS_PLUS. Usado para decidir se cria ledger PJ (Business/BusinessPlus).</param>
public sealed record TenantCreatedIntegrationEvent(Guid TenantId, string Name, string PlanCode) : IntegrationEvent;
