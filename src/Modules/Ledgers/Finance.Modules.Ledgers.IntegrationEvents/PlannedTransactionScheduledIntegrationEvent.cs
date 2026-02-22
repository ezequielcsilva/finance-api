using Finance.Common.Application.EventBus;

namespace Finance.Modules.Ledgers.IntegrationEvents;

public sealed record PlannedTransactionScheduledIntegrationEvent(
    Guid TenantId,
    Guid PlannedTransactionId,
    DateOnly PlannedDate,
    decimal Amount,
    string Status) : IntegrationEvent;
