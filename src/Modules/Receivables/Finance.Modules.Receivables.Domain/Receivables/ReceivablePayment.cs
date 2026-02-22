using Finance.Common.Domain;

namespace Finance.Modules.Receivables.Domain.Receivables;

public sealed class ReceivablePayment : Entity, ITenantEntity
{
    private ReceivablePayment()
    {
    }

    private ReceivablePayment(
        Guid id,
        Guid tenantId,
        Guid receivableId,
        decimal amount,
        DateTime occurredAtUtc,
        Guid depositAccountId,
        Guid? linkedTransactionId)
    {
        Id = id;
        TenantId = tenantId;
        ReceivableId = receivableId;
        Amount = amount;
        OccurredAtUtc = occurredAtUtc;
        DepositAccountId = depositAccountId;
        LinkedTransactionId = linkedTransactionId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid ReceivableId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime OccurredAtUtc { get; private set; }
    public Guid DepositAccountId { get; private set; }
    public Guid? LinkedTransactionId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static ReceivablePayment Create(
        Guid tenantId,
        Guid receivableId,
        decimal amount,
        DateTime occurredAtUtc,
        Guid depositAccountId,
        Guid? linkedTransactionId = null)
    {
        return new ReceivablePayment(
            Guid.NewGuid(),
            tenantId,
            receivableId,
            amount,
            occurredAtUtc,
            depositAccountId,
            linkedTransactionId);
    }
}
