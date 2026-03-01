using Finance.Common.Domain;

namespace Finance.Modules.Cash.Domain.Transactions;

public sealed record TransactionCreatedDomainEvent(
    Guid TenantId,
    Guid TransactionId,
    Guid AccountId,
    decimal Amount,
    DateTime OccurredAtUtc) : DomainEvent;
