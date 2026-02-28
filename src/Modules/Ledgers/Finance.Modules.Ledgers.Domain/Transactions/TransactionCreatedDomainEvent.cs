using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.Transactions;

/// <summary>
/// Padrão Evently: domain event carrega apenas IDs/value types para serialização/outbox.
/// </summary>
public sealed record TransactionCreatedDomainEvent(
    Guid TenantId,
    Guid TransactionId,
    Guid AccountId,
    decimal Amount,
    DateTime OccurredAtUtc,
    Guid? TransferGroupId,
    string? TransferKind,
    Guid? InitiatorUserId = null) : DomainEvent, IInitiatorDomainEvent;

public sealed record TransactionDeletedDomainEvent(Guid TenantId, Guid TransactionId, decimal Amount, Guid AccountId, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;
