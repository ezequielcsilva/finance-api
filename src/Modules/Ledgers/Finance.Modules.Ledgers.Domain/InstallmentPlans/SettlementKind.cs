namespace Finance.Modules.Ledgers.Domain.InstallmentPlans;

/// <summary>
/// Tipo de quitação de parcelamento.
/// </summary>
public enum SettlementKind
{
    /// <summary>
    /// Quitação vinculada a uma parcela específica (parcial ou total).
    /// </summary>
    ByInstallment = 0,

    /// <summary>
    /// Amortização extraordinária no saldo total do plano (sem parcela fixa).
    /// </summary>
    Extraordinary = 1
}
