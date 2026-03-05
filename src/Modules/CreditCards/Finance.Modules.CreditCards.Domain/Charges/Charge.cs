using Finance.Common.Domain;

namespace Finance.Modules.CreditCards.Domain.Charges;

public sealed class Charge : Entity, ITenantEntity
{
    private Charge() { }

    public Charge(
        Guid id,
        Guid tenantId,
        Guid statementId,
        decimal amount,
        string? description,
        DateTime occurredAtUtc,
        Guid? categoryId,
        string? notes,
        Guid? installmentGroupId,
        int? installmentIndex,
        int? installmentCount)
    {
        if (amount > 0)
        {
            throw new ArgumentException("Charge amount must be <= 0", nameof(amount));
        }

        Id = id;
        TenantId = tenantId;
        StatementId = statementId;
        Amount = amount;
        Description = description;
        OccurredAtUtc = occurredAtUtc;
        CategoryId = categoryId;
        Notes = notes;
        InstallmentGroupId = installmentGroupId;
        InstallmentIndex = installmentIndex;
        InstallmentCount = installmentCount;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid StatementId { get; private set; }
    public decimal Amount { get; private set; }
    public string? Description { get; private set; }
    public DateTime OccurredAtUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public Guid? CategoryId { get; private set; }
    public string? Notes { get; private set; }
    public Guid? InstallmentGroupId { get; private set; }
    public int? InstallmentIndex { get; private set; }
    public int? InstallmentCount { get; private set; }
    public DateTime? PaidAtUtc { get; private set; }

    public void MarkPaid(DateTime paidAtUtc)
    {
        if (PaidAtUtc.HasValue)
        {
            return;
        }

        PaidAtUtc = paidAtUtc;
    }
}
