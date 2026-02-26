using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.GenerateForInstallmentPlan;

public sealed record GeneratePlannedTransactionsForInstallmentPlanCommand(Guid InstallmentPlanId)
    : ICommand<GeneratePlannedTransactionsForInstallmentPlanResponse>;
