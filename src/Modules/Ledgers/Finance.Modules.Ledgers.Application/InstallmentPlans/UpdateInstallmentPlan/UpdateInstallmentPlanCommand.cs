using Finance.Common.Application.Messaging;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans.UpdateInstallmentPlan;

public sealed record UpdateInstallmentPlanCommand(
    Guid InstallmentPlanId,
    string? Description = null,
    Guid? CategoryId = null,
    decimal? TotalAmount = null,
    int? InstallmentCount = null,
    DateOnly? PurchaseDate = null,
    DateOnly? FirstInstallmentDate = null) : ICommand;
