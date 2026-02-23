using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Domain.Transactions;

public sealed record TransactionCreatedDomainEvent(Transaction Transaction, Guid? InitiatorUserId = null) : DomainEvent, IInitiatorDomainEvent;

public sealed record TransactionDeletedDomainEvent(Transaction Transaction, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;
