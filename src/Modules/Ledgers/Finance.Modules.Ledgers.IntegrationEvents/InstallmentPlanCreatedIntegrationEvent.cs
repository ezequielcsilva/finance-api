using Finance.Common.Application.EventBus;

namespace Finance.Modules.Ledgers.IntegrationEvents;

public sealed record InstallmentPlanCreatedIntegrationEvent(
    Guid TenantId,
    Guid InstallmentPlanId) : IntegrationEvent;
