using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.Ledgers;

public sealed record LedgerUpdatedDomainEvent(Guid TenantId, Guid LedgerId, string Name, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;

public sealed record LedgerDeletedDomainEvent(Guid TenantId, Guid LedgerId, string Name, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;
