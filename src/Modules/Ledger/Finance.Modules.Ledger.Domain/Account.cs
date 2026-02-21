using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Domain;

public sealed class Account : Entity, ITenantEntity
{
    private Account()
    {
    }

    private Account(Guid id, Guid tenantId, Guid ledgerId, string name, string accountNumber)
    {
        Id = id;
        TenantId = tenantId;
        LedgerId = ledgerId;
        Name = name;
        AccountNumber = accountNumber;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid LedgerId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string AccountNumber { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }

    public static Account Create(Guid tenantId, Guid ledgerId, string name, string accountNumber)
    {
        return new Account(Guid.NewGuid(), tenantId, ledgerId, name, accountNumber);
    }
}
