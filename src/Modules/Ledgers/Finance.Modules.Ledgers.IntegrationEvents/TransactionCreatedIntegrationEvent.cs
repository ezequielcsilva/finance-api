using Finance.Common.Application.EventBus;

namespace Finance.Modules.Ledgers.IntegrationEvents;

public sealed record TransactionCreatedIntegrationEvent(
    Guid TenantId,
    Guid TransactionId,
    Guid AccountId,
    Guid LedgerId,
    string LedgerName,
    decimal Amount,
    DateTime OccurredAtUtc) : IntegrationEvent;
