using Finance.Common.Domain;

namespace Finance.Modules.Cash.Domain.Transactions;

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
        string? notes,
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
        Notes = notes;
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

    /// <summary>Logical reference to Taxonomy category; no FK to other modules.</summary>
    public Guid? CategoryId { get; private set; }

    public string? Notes { get; private set; }

    public static Transaction Create(
        Guid tenantId,
        Guid accountId,
        decimal amount,
        string description,
        DateTime occurredAtUtc,
        Guid? categoryId = null,
        string? notes = null)
    {
        var transaction = new Transaction(
            Guid.NewGuid(),
            tenantId,
            accountId,
            amount,
            description,
            notes,
            occurredAtUtc,
            null,
            null,
            null,
            categoryId);
        transaction.Raise(new TransactionCreatedDomainEvent(tenantId, transaction.Id, accountId, amount, occurredAtUtc));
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
            null,
            occurredAtUtc,
            reversalOfTransactionId,
            null,
            null,
            null);
        transaction.Raise(new TransactionCreatedDomainEvent(tenantId, transaction.Id, accountId, amount, occurredAtUtc));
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
            null,
            occurredAtUtc,
            null,
            transferGroupId,
            transferKind,
            categoryId);
        transaction.Raise(new TransactionCreatedDomainEvent(tenantId, transaction.Id, accountId, amount, occurredAtUtc));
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
