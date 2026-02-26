using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.PlannedTransactions;

/// <summary>
/// Payload serializável para outbox; evita referência à entidade na serialização.
/// </summary>
public sealed record PlannedTransactionScheduledDomainEvent(
    Guid TenantId,
    Guid PlannedTransactionId,
    DateOnly PlannedDate,
    decimal Amount,
    string Status) : DomainEvent;
