using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.TransferPlans;

/// <summary>
/// Padrão Evently: domain event carrega apenas IDs/value types para serialização/outbox.
/// </summary>
public sealed record TransferPlanUpdatedDomainEvent(Guid TenantId, Guid TransferPlanId, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;

public sealed record TransferPlanDeletedDomainEvent(Guid TenantId, Guid TransferPlanId, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;
