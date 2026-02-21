using Finance.Common.Domain;
using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Domain.Transactions;

public sealed record TransactionCreatedDomainEvent(Transaction Transaction) : DomainEvent;
