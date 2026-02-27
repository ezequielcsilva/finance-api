using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.InstallmentPlans;

public sealed record InstallmentPlanUpdatedDomainEvent(InstallmentPlan InstallmentPlan) : DomainEvent;
