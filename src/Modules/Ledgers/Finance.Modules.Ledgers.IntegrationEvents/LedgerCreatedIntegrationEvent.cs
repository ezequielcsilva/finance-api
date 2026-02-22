using Finance.Common.Application.EventBus;

namespace Finance.Modules.Ledgers.IntegrationEvents;

/// <param name="LedgerType">0 = PJ (business), 1 = PF (personal)</param>
public sealed record LedgerCreatedIntegrationEvent(
    Guid TenantId,
    Guid LedgerId,
    string LedgerName,
    int LedgerType) : IntegrationEvent;
