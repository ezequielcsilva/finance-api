using Finance.Common.Application.EventBus;

namespace Finance.Modules.Tenants.IntegrationEvents;

/// <param name="Plan">0=Free, 1=Pro, 2=Business. Usado para decidir se cria ledger PJ (apenas planos pagos).</param>
public sealed record TenantCreatedIntegrationEvent(Guid TenantId, string Name, int Plan) : IntegrationEvent;
