using Finance.Common.Application.EventBus;

namespace Finance.Modules.Ledgers.IntegrationEvents;

/// <param name="LedgerType">0 = PJ (business), 1 = PF (personal)</param>
public sealed record TransactionCreatedIntegrationEvent(
    Guid TenantId,
    Guid TransactionId,
    Guid AccountId,
    Guid LedgerId,
    string LedgerName,
    int LedgerType,
    decimal Amount,
    DateTime OccurredAtUtc) : IntegrationEvent;
