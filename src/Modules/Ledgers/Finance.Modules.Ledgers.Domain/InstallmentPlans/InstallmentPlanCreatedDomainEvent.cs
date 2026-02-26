using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.InstallmentPlans;

public sealed record InstallmentPlanCreatedDomainEvent(InstallmentPlan InstallmentPlan) : DomainEvent;
