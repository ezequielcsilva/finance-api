using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain.PlannedTransactions;

namespace Finance.Modules.Ledgers.Domain;

public sealed class PlannedTransaction : Entity, ITenantEntity
{
    private PlannedTransaction()
    {
    }

    private PlannedTransaction(
        Guid id,
        Guid tenantId,
        Guid ledgerId,
        decimal amount,
        DateOnly plannedDate,
        string sourceType,
        Guid? sourceId,
        string status,
        Guid? linkedTransactionId)
    {
        Id = id;
        TenantId = tenantId;
        LedgerId = ledgerId;
        Amount = amount;
        PlannedDate = plannedDate;
        SourceType = sourceType;
        SourceId = sourceId;
        Status = status;
        LinkedTransactionId = linkedTransactionId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid LedgerId { get; private set; }

    public decimal Amount { get; private set; }

    public DateOnly PlannedDate { get; private set; }

    public string SourceType { get; private set; } = string.Empty;

    public Guid? SourceId { get; private set; }

    public string Status { get; private set; } = string.Empty;

    public Guid? LinkedTransactionId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static PlannedTransaction Create(
        Guid tenantId,
        Guid ledgerId,
        decimal amount,
        DateOnly plannedDate,
        string sourceType,
        Guid? sourceId)
    {
        var planned = new PlannedTransaction(
            Guid.NewGuid(),
            tenantId,
            ledgerId,
            amount,
            plannedDate,
            sourceType,
            sourceId,
            PlannedTransactionStatus.Planned,
            null);
        planned.Raise(new PlannedTransactionScheduledDomainEvent(
            tenantId,
            planned.Id,
            plannedDate,
            amount,
            PlannedTransactionStatus.Planned));
        return planned;
    }

    public void MarkAsPosted(Guid linkedTransactionId)
    {
        Status = PlannedTransactionStatus.Posted;
        LinkedTransactionId = linkedTransactionId;
    }

    public void MarkAsSkipped()
    {
        Status = PlannedTransactionStatus.Skipped;
    }
}
