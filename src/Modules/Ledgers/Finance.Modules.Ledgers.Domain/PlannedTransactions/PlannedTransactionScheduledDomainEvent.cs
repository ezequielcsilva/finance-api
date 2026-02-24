using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Domain.PlannedTransactions;

public sealed record PlannedTransactionScheduledDomainEvent(PlannedTransaction PlannedTransaction) : DomainEvent;
