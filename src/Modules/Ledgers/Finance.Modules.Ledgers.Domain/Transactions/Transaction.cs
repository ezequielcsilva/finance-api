using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.Transactions;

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
        Guid? categoryId,
        Guid? costCenterId,
        string? tags)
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
        CostCenterId = costCenterId;
        Tags = tags;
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

    public Guid? CostCenterId { get; private set; }

    public string? Tags { get; private set; }

    public static Transaction Create(
        Guid tenantId,
        Guid accountId,
        decimal amount,
        string description,
        DateTime occurredAtUtc,
        Guid? categoryId = null,
        Guid? costCenterId = null,
        string? tags = null,
        Guid? initiatorUserId = null)
    {
        var transaction = new Transaction(
            Guid.NewGuid(),
            tenantId,
            accountId,
            amount,
            description,
            occurredAtUtc,
            null,
            null,
            null,
            categoryId,
            costCenterId,
            tags);

        transaction.Raise(new TransactionCreatedDomainEvent(
            tenantId,
            transaction.Id,
            accountId,
            amount,
            occurredAtUtc,
            null,
            null,
            initiatorUserId));

        return transaction;
    }

    public static Transaction CreateReversal(
        Guid tenantId,
        Guid accountId,
        Guid reversalOfTransactionId,
        decimal amount,
        string description,
        DateTime occurredAtUtc,
        Guid? initiatorUserId = null)
    {
        var transaction = new Transaction(
            Guid.NewGuid(),
            tenantId,
            accountId,
            amount,
            description,
            occurredAtUtc,
            reversalOfTransactionId,
            null,
            null,
            null,
            null,
            null);

        transaction.Raise(new TransactionCreatedDomainEvent(
            tenantId,
            transaction.Id,
            accountId,
            amount,
            occurredAtUtc,
            null,
            null,
            initiatorUserId));

        return transaction;
    }

    public static Transaction CreateTransfer(
        Guid tenantId,
        Guid accountId,
        decimal amount,
        string description,
        DateTime occurredAtUtc,
        Guid transferGroupId,
        string transferKind,
        Guid? categoryId = null,
        Guid? initiatorUserId = null)
    {
        var transaction = new Transaction(
            Guid.NewGuid(),
            tenantId,
            accountId,
            amount,
            description,
            occurredAtUtc,
            null,
            transferGroupId,
            transferKind,
            categoryId,
            null,
            null);

        transaction.Raise(new TransactionCreatedDomainEvent(
            tenantId,
            transaction.Id,
            accountId,
            amount,
            occurredAtUtc,
            transferGroupId,
            transferKind,
            initiatorUserId));

        return transaction;
    }

    public void SetCategory(Guid? categoryId)
    {
        if (TransferGroupId != null)
        {
            throw new InvalidOperationException("Cannot reclassify a transfer transaction");
        }

        CategoryId = categoryId;
    }

    public void PrepareForDeletion(Guid initiatorUserId)
    {
        Raise(new TransactionDeletedDomainEvent(TenantId, Id, Amount, AccountId, initiatorUserId));
    }
}
