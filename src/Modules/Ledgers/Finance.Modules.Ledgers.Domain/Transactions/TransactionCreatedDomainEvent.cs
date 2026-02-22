using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Domain.Transactions;

public sealed record TransactionCreatedDomainEvent(Transaction Transaction) : DomainEvent;
