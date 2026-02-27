using Finance.Common.Application.Messaging;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans.CreateInstallmentPlan;

public sealed record CreateInstallmentPlanCommand(
    Guid AccountId,
    InstallmentPlanKind Kind,
    string Description,
    Guid? CategoryId,
    decimal TotalAmount,
    int InstallmentCount,
    DateOnly? PurchaseDate,
    DateOnly? FirstInstallmentDate) : ICommand<Guid>;
