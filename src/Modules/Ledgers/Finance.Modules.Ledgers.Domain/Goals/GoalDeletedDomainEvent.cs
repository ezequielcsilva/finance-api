using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.Goals;

/// <summary>
/// Padrão Evently: domain event carrega apenas IDs/value types para serialização/outbox.
/// </summary>
public sealed record GoalDeletedDomainEvent(Guid TenantId, Guid GoalId, decimal? TargetAmount, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;
