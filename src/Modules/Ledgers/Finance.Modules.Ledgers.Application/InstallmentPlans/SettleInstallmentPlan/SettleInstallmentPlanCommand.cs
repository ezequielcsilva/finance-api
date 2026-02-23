using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans.SettleInstallmentPlan;

public sealed record SettleInstallmentPlanCommand(
    Guid InstallmentPlanId,
    Guid AccountId,
    decimal SettledAmount,
    decimal DiscountAmount = 0,
    DateTime? OccurredAtUtc = null) : ICommand;
