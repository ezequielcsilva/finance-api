using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain;

/// <summary>
/// Quitação antecipada de parcelamento. Scaffold-only (sem regras completas nesta entrega).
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
        DateTime settledAtUtc)
    {
        Id = id;
        InstallmentPlanId = installmentPlanId;
        SettledAmount = settledAmount;
        DiscountAmount = discountAmount;
        SettledAtUtc = settledAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid InstallmentPlanId { get; private set; }

    public decimal SettledAmount { get; private set; }

    public decimal DiscountAmount { get; private set; }

    public DateTime SettledAtUtc { get; private set; }

    public static InstallmentSettlement Create(
        Guid installmentPlanId,
        decimal settledAmount,
        decimal discountAmount)
    {
        return new InstallmentSettlement(
            Guid.NewGuid(),
            installmentPlanId,
            settledAmount,
            discountAmount,
            DateTime.UtcNow);
    }
}
