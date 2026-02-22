using Finance.Common.Application.EventBus;

namespace Finance.Modules.Tenants.IntegrationEvents;

public sealed record TenantCreatedIntegrationEvent(Guid TenantId, string Name) : IntegrationEvent;
