using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.Accounts;

/// <summary>
/// Padrão Evently: domain event carrega apenas IDs/value types para serialização/outbox.
/// </summary>
public sealed record AccountUpdatedDomainEvent(Guid TenantId, Guid AccountId, string Name, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;

public sealed record AccountDeletedDomainEvent(Guid TenantId, Guid AccountId, string Name, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;
