using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Domain.Ledgers;

public sealed record LedgerUpdatedDomainEvent(Ledger Ledger, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;

public sealed record LedgerDeletedDomainEvent(Ledger Ledger, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;
