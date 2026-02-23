using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Domain.TransferPlans;

public sealed record TransferPlanUpdatedDomainEvent(TransferPlan TransferPlan, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;

public sealed record TransferPlanDeletedDomainEvent(TransferPlan TransferPlan, Guid? InitiatorUserId) : DomainEvent, IInitiatorDomainEvent;
