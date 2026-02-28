using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.Ledgers;

/// <summary>
/// Padrão Evently: domain event carrega apenas IDs/value types para serialização/outbox.
/// </summary>
public sealed record LedgerCreatedDomainEvent(Guid TenantId, Guid LedgerId, string Name, LedgerType Type) : DomainEvent;
