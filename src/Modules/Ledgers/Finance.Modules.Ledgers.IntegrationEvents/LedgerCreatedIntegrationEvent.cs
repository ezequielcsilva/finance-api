using Finance.Common.Application.EventBus;

namespace Finance.Modules.Ledgers.IntegrationEvents;

public sealed record LedgerCreatedIntegrationEvent(
    Guid TenantId,
    Guid LedgerId,
    string LedgerName) : IntegrationEvent;
