using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Domain.Accounts;

public sealed record AccountUpdatedDomainEvent(Account Account, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;

public sealed record AccountDeletedDomainEvent(Account Account, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;
