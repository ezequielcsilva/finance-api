using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.InstallmentPlans;

/// <summary>
/// Quitação de parcelamento: por parcela (parcial/total) ou amortização extraordinária.
/// </summary>
public sealed class InstallmentSettlement : Entity
{
    private InstallmentSettlement()
    {
    }

    private InstallmentSettlement(
        Guid id,
        Guid installmentPlanId,
        decimal settledAmount,
        decimal discountAmount,
        DateTime settledAtUtc,
        SettlementKind settlementKind,
        int? installmentNumber,
        Guid? transactionId)
    {
        Id = id;
        InstallmentPlanId = installmentPlanId;
        SettledAmount = settledAmount;
        DiscountAmount = discountAmount;
        SettledAtUtc = settledAtUtc;
        SettlementKind = settlementKind;
        InstallmentNumber = installmentNumber;
        TransactionId = transactionId;
    }

    public Guid Id { get; private set; }

    public Guid InstallmentPlanId { get; private set; }

    public decimal SettledAmount { get; private set; }

    public decimal DiscountAmount { get; private set; }

    public DateTime SettledAtUtc { get; private set; }

    public SettlementKind SettlementKind { get; private set; }

    /// <summary>
    /// Número da parcela (1-based) quando SettlementKind = ByInstallment; null para Extraordinary.
    /// </summary>
    public int? InstallmentNumber { get; private set; }

    /// <summary>
    /// Transação efetivada gerada por esta quitação (para rastreabilidade).
    /// </summary>
    public Guid? TransactionId { get; private set; }

    /// <summary>
    /// Valor líquido quitado (SettledAmount - DiscountAmount).
    /// </summary>
    public decimal NetAmount => SettledAmount - DiscountAmount;

    public static InstallmentSettlement Create(
        Guid installmentPlanId,
        decimal settledAmount,
        decimal discountAmount,
        SettlementKind settlementKind,
        int? installmentNumber = null,
        Guid? transactionId = null)
    {
        if (settlementKind == SettlementKind.ByInstallment && !installmentNumber.HasValue)
        {
            throw new ArgumentException("InstallmentNumber is required when SettlementKind is ByInstallment.", nameof(installmentNumber));
        }

        if (settlementKind == SettlementKind.Extraordinary && installmentNumber.HasValue)
        {
            throw new ArgumentException("InstallmentNumber must be null when SettlementKind is Extraordinary.", nameof(installmentNumber));
        }

        return new InstallmentSettlement(
            Guid.NewGuid(),
            installmentPlanId,
            settledAmount,
            discountAmount,
            DateTime.UtcNow,
            settlementKind,
            installmentNumber,
            transactionId);
    }

    /// <summary>
    /// Vincula a transação efetivada gerada por esta quitação.
    /// </summary>
    public void LinkTransaction(Guid transactionId)
    {
        TransactionId = transactionId;
    }
}
