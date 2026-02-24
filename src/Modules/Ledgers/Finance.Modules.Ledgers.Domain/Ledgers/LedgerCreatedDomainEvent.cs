using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Domain.Ledgers;

public sealed record LedgerCreatedDomainEvent(Ledger Ledger) : DomainEvent;
