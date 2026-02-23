using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.Reconciliation;

/// <summary>
/// Represents a potential discrepancy detected by the reconciliation job (e.g. duplicate transactions).
/// </summary>
public sealed class ReconciliationDiscrepancy : Entity, ITenantEntity
{
    private ReconciliationDiscrepancy()
    {
    }

    private ReconciliationDiscrepancy(
        Guid id,
        Guid tenantId,
        Guid accountId,
        ReconciliationDiscrepancyType discrepancyType,
        string transactionIdsJson,
        decimal amount,
        DateOnly occurredDate,
        string description,
        DateTime detectedAtUtc)
    {
        Id = id;
        TenantId = tenantId;
        AccountId = accountId;
        DiscrepancyType = discrepancyType;
        TransactionIdsJson = transactionIdsJson;
        Amount = amount;
        OccurredDate = occurredDate;
        Description = description;
        DetectedAtUtc = detectedAtUtc;
        Status = ReconciliationDiscrepancyStatus.Pending;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid AccountId { get; private set; }

    public ReconciliationDiscrepancyType DiscrepancyType { get; private set; }

    /// <summary>
    /// JSON array of transaction IDs (e.g. ["guid1","guid2"]) involved in this discrepancy.
    /// </summary>
    public string TransactionIdsJson { get; private set; } = string.Empty;

    public decimal Amount { get; private set; }

    public DateOnly OccurredDate { get; private set; }

    public string Description { get; private set; } = string.Empty;

    public DateTime DetectedAtUtc { get; private set; }

    public ReconciliationDiscrepancyStatus Status { get; private set; }

    public static ReconciliationDiscrepancy Create(
        Guid tenantId,
        Guid accountId,
        ReconciliationDiscrepancyType discrepancyType,
        IReadOnlyList<Guid> transactionIds,
        decimal amount,
        DateOnly occurredDate,
        string description)
    {
        string json = System.Text.Json.JsonSerializer.Serialize(transactionIds.Select(id => id.ToString()).ToArray());
        return new ReconciliationDiscrepancy(
            Guid.NewGuid(),
            tenantId,
            accountId,
            discrepancyType,
            json,
            amount,
            occurredDate,
            description,
            DateTime.UtcNow);
    }

    public void MarkAsReviewed()
    {
        Status = ReconciliationDiscrepancyStatus.Reviewed;
    }

    public void MarkAsResolved()
    {
        Status = ReconciliationDiscrepancyStatus.Resolved;
    }
}
