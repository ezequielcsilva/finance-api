using Finance.Common.Domain;

namespace Finance.Modules.Analytics.Domain;

public sealed class ObligationSnapshot : ITenantEntity
{
    private ObligationSnapshot()
    {
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid PlannedTransactionId { get; private set; }
    public DateOnly PlannedDate { get; private set; }
    public decimal Amount { get; private set; }
    public string Status { get; private set; } = string.Empty;

    public static ObligationSnapshot Create(
        Guid tenantId,
        Guid plannedTransactionId,
        DateOnly plannedDate,
        decimal amount,
        string status)
    {
        return new ObligationSnapshot
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            PlannedTransactionId = plannedTransactionId,
            PlannedDate = plannedDate,
            Amount = amount,
            Status = status
        };
    }
}
