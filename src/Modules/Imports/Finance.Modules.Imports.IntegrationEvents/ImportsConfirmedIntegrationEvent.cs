using Finance.Common.Application.EventBus;

namespace Finance.Modules.Imports.IntegrationEvents;

public sealed record ImportsConfirmedIntegrationEvent(
    Guid TenantId,
    Guid JobId,
    ImportDestinationType DestinationType,
    Guid DestinationId,
    IReadOnlyList<ImportItemDto> Items,
    string? IdempotencyKey) : IntegrationEvent;
