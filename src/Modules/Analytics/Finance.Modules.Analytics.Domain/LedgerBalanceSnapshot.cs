using Finance.Common.Domain;

namespace Finance.Modules.Analytics.Domain;

public sealed class LedgerBalanceSnapshot : ITenantEntity
{
    private LedgerBalanceSnapshot()
    {
    }

    public Guid TenantId { get; private set; }
    public Guid LedgerId { get; private set; }
    public string LedgerName { get; private set; } = string.Empty;
    public decimal Balance { get; private set; }

    public static LedgerBalanceSnapshot Create(Guid tenantId, Guid ledgerId, string ledgerName, decimal balance)
    {
        return new LedgerBalanceSnapshot
        {
            TenantId = tenantId,
            LedgerId = ledgerId,
            LedgerName = ledgerName,
            Balance = balance
        };
    }

    public void AddBalance(decimal amount)
    {
        Balance += amount;
    }
}
