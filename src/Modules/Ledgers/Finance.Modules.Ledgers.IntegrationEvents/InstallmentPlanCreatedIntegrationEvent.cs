using Finance.Common.Application.EventBus;
using Newtonsoft.Json;

namespace Finance.Modules.Ledgers.IntegrationEvents;

/// <summary>
/// Required.Always garante que deserialização falhe com erro claro se TenantId/InstallmentPlanId
/// estiverem ausentes no JSON (evita Guid.Empty silencioso no ProcessInboxJob).
/// </summary>
public sealed record InstallmentPlanCreatedIntegrationEvent(
    [property: JsonProperty(Required = Required.Always)]
    Guid TenantId,
    [property: JsonProperty(Required = Required.Always)]
    Guid InstallmentPlanId) : IntegrationEvent;
