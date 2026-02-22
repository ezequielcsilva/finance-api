using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain;

/// <summary>
/// Compra parcelada. Scaffold-only (sem regras completas nesta entrega).
/// </summary>
public sealed class InstallmentPlan : Entity, ITenantEntity
{
    private InstallmentPlan()
    {
    }

    private InstallmentPlan(
        Guid id,
        Guid tenantId,
        Guid accountId,
        decimal totalAmount,
        int installmentCount,
        DateTime createdAtUtc)
    {
        Id = id;
        TenantId = tenantId;
        AccountId = accountId;
        TotalAmount = totalAmount;
        InstallmentCount = installmentCount;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid AccountId { get; private set; }

    public decimal TotalAmount { get; private set; }

    public int InstallmentCount { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static InstallmentPlan Create(Guid tenantId, Guid accountId, decimal totalAmount, int installmentCount)
    {
        return new InstallmentPlan(
            Guid.NewGuid(),
            tenantId,
            accountId,
            totalAmount,
            installmentCount,
            DateTime.UtcNow);
    }
}
