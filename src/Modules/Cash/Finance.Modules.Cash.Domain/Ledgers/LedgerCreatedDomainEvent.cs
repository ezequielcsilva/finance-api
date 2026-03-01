using Finance.Common.Domain;

namespace Finance.Modules.Cash.Domain.Ledgers;

public sealed record LedgerCreatedDomainEvent(Guid TenantId, Guid LedgerId, string Name, LedgerType Type) : DomainEvent;
