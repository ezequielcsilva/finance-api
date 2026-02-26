using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans.SettleInstallmentPlan;

/// <summary>
/// Comando para quitar parcela (parcial/total) ou amortização extraordinária.
/// Quando InstallmentNumber é informado: quitação por parcela.
/// Quando null: amortização extraordinária no saldo total.
/// </summary>
public sealed record SettleInstallmentPlanCommand(
    Guid InstallmentPlanId,
    Guid AccountId,
    decimal SettledAmount,
    decimal DiscountAmount = 0,
    DateTime? OccurredAtUtc = null,
    int? InstallmentNumber = null) : ICommand;
