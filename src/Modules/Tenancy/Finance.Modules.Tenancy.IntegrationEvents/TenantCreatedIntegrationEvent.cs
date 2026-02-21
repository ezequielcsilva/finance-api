using Finance.Common.Application.EventBus;

namespace Finance.Modules.Tenancy.IntegrationEvents;

public sealed record TenantCreatedIntegrationEvent(Guid TenantId, string Name) : IntegrationEvent;
