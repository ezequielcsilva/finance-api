using Finance.Common.Application.EventBus;
using Newtonsoft.Json;

namespace Finance.Modules.Ledgers.IntegrationEvents;

public sealed record InstallmentPlanUpdatedIntegrationEvent(
    [property: JsonProperty(Required = Required.Always)]
    Guid TenantId,
    [property: JsonProperty(Required = Required.Always)]
    Guid InstallmentPlanId) : IntegrationEvent;
