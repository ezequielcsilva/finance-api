using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain.Transactions;

namespace Finance.Modules.Ledgers.Domain;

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
            categoryId);

        transaction.Raise(new TransactionCreatedDomainEvent(transaction));

        return transaction;
    }

    public static Transaction CreateReversal(
        Guid tenantId,
        Guid accountId,
        Guid reversalOfTransactionId,
        decimal amount,
        string description,
        DateTime occurredAtUtc)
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
            null);

        transaction.Raise(new TransactionCreatedDomainEvent(transaction));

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
        Guid? categoryId = null)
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
            categoryId);

        transaction.Raise(new TransactionCreatedDomainEvent(transaction));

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
}
