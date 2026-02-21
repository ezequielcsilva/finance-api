using Finance.Common.Domain;

namespace Finance.Modules.Analytics.Domain;

public sealed class CashDailySnapshot : Entity, ITenantEntity
{
    private CashDailySnapshot()
    {
    }

    private CashDailySnapshot(Guid id, Guid tenantId, Guid ledgerId, DateOnly date, decimal balance, decimal burnRate)
    {
        Id = id;
        TenantId = tenantId;
        LedgerId = ledgerId;
        Date = date;
        Balance = balance;
        BurnRate = burnRate;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid LedgerId { get; private set; }

    public DateOnly Date { get; private set; }

    public decimal Balance { get; private set; }

    public decimal BurnRate { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static CashDailySnapshot Create(Guid tenantId, Guid ledgerId, DateOnly date, decimal balance, decimal burnRate)
    {
        return new CashDailySnapshot(Guid.NewGuid(), tenantId, ledgerId, date, balance, burnRate);
    }
}
