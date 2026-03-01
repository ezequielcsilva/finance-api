using Finance.Common.Domain;

namespace Finance.Modules.CreditCards.Domain.Payments;

public sealed class Payment : Entity, ITenantEntity
{
    private Payment() { }

    public Payment(
        Guid id,
        Guid tenantId,
        Guid statementId,
        decimal amount,
        DateTime occurredAtUtc,
        string? description,
        Guid transferGroupId)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Payment amount must be > 0", nameof(amount));
        }

        Id = id;
        TenantId = tenantId;
        StatementId = statementId;
        Amount = amount;
        OccurredAtUtc = occurredAtUtc;
        Description = description;
        TransferGroupId = transferGroupId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid StatementId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime OccurredAtUtc { get; private set; }
    public string? Description { get; private set; }
    public Guid TransferGroupId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
}
