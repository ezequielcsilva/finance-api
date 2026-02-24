using Finance.Common.Application.EventBus;

namespace Finance.Modules.Tenants.IntegrationEvents;

/// <param name="Plan">0=Free, 1=Pro, 2=Business. Quando pago (Pro/Business), o Ledgers cria o ledger PJ (Business).</param>
public sealed record SubscriptionPlanUpgradedIntegrationEvent(Guid TenantId, int Plan) : IntegrationEvent;
