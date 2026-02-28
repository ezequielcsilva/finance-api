using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.Bills;

/// <summary>
/// Padrão Evently: domain event carrega apenas IDs/value types para serialização/outbox.
/// </summary>
public sealed record BillCreatedDomainEvent(
    Guid TenantId,
    Guid BillId,
    Guid LedgerId,
    decimal Amount,
    int DueDay,
    string Frequency,
    Guid? InitiatorUserId = null) : DomainEvent, IInitiatorDomainEvent;

public sealed record BillUpdatedDomainEvent(Guid TenantId, Guid BillId, decimal Amount, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;

public sealed record BillDeletedDomainEvent(Guid TenantId, Guid BillId, decimal Amount, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;
