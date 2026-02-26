using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans.GetInstallmentPlans;

public sealed record InstallmentPlanResponse(
    Guid Id,
    Guid LedgerId,
    Guid AccountId,
    InstallmentPlanKind Kind,
    string Description,
    Guid? CategoryId,
    decimal TotalAmount,
    int InstallmentCount,
    DateOnly PurchaseDate,
    DateOnly FirstInstallmentDate,
    DateTime CreatedAtUtc,
    decimal TotalSettledAmount,
    decimal RemainingBalance,
    int SettledInstallmentCount);
