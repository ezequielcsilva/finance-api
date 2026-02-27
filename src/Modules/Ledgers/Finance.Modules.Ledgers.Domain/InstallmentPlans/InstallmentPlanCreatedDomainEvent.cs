using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.InstallmentPlans;

/// <summary>
/// Padrão Evently: domain event carrega apenas IDs para serialização/outbox (sem entidade aninhada).
/// </summary>
public sealed record InstallmentPlanCreatedDomainEvent(Guid InstallmentPlanId, Guid TenantId) : DomainEvent;
