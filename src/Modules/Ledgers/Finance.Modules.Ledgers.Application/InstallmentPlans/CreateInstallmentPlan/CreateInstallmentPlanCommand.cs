using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans.CreateInstallmentPlan;

public sealed record CreateInstallmentPlanCommand(
    Guid AccountId,
    decimal TotalAmount,
    int InstallmentCount) : ICommand<Guid>;
