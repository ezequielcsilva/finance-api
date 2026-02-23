namespace Finance.Modules.Ledgers.Application.InstallmentPlans.GetInstallmentPlans;

public sealed record InstallmentPlanResponse(
    Guid Id,
    Guid AccountId,
    decimal TotalAmount,
    int InstallmentCount,
    DateTime CreatedAtUtc);
