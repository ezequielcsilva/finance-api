using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Domain;

public sealed class Transaction : Entity, ITenantEntity
{
    private Transaction()
    {
    }

    private Transaction(
        Guid id,
        Guid tenantId,
        Guid accountId,
        decimal amount,
        string description,
        DateTime occurredAtUtc,
        Guid? reversalOfTransactionId,
        Guid? transferGroupId,
        string? transferKind,
        Guid? categoryId)
    {
        Id = id;
        TenantId = tenantId;
        AccountId = accountId;
        Amount = amount;
        Description = description;
        OccurredAtUtc = occurredAtUtc;
        ReversalOfTransactionId = reversalOfTransactionId;
        TransferGroupId = transferGroupId;
        TransferKind = transferKind;
        CategoryId = categoryId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid AccountId { get; private set; }

    public decimal Amount { get; private set; }

    public string Description { get; private set; } = string.Empty;

    public DateTime OccurredAtUtc { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public Guid? ReversalOfTransactionId { get; private set; }

    public Guid? TransferGroupId { get; private set; }

    public string? TransferKind { get; private set; }

    public Guid? CategoryId { get; private set; }

    public static Transaction Create(
        Guid tenantId,
        Guid accountId,
        decimal amount,
        string description,
        DateTime occurredAtUtc,
        Guid? categoryId = null)
    {
        return new Transaction(
            Guid.NewGuid(),
            tenantId,
            accountId,
            amount,
            description,
            occurredAtUtc,
            null,
            null,
            null,
            categoryId);
    }

    public static Transaction CreateReversal(
        Guid tenantId,
        Guid accountId,
        Guid reversalOfTransactionId,
        decimal amount,
        string description,
        DateTime occurredAtUtc)
    {
        return new Transaction(
            Guid.NewGuid(),
            tenantId,
            accountId,
            amount,
            description,
            occurredAtUtc,
            reversalOfTransactionId,
            null,
            null,
            null);
    }

    public static Transaction CreateTransfer(
        Guid tenantId,
        Guid accountId,
        decimal amount,
        string description,
        DateTime occurredAtUtc,
        Guid transferGroupId,
        string transferKind,
        Guid? categoryId = null)
    {
        return new Transaction(
            Guid.NewGuid(),
            tenantId,
            accountId,
            amount,
            description,
            occurredAtUtc,
            null,
            transferGroupId,
            transferKind,
            categoryId);
    }

    public void SetCategory(Guid? categoryId)
    {
        if (TransferGroupId != null)
        {
            throw new InvalidOperationException("Cannot reclassify a transfer transaction");
        }

        CategoryId = categoryId;
    }
}
