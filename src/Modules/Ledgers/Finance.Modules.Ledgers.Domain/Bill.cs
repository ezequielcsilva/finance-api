using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain.Bills;

namespace Finance.Modules.Ledgers.Domain;

public sealed class Bill : Entity, ITenantEntity
{
    private Bill()
    {
    }

    private Bill(
        Guid id,
        Guid tenantId,
        Guid ledgerId,
        string name,
        decimal amount,
        int dueDay,
        BillFrequency frequency,
        string category,
        bool isEssential,
        Guid paymentAccountId)
    {
        Id = id;
        TenantId = tenantId;
        LedgerId = ledgerId;
        Name = name;
        Amount = amount;
        DueDay = dueDay;
        Frequency = frequency;
        Category = category;
        IsEssential = isEssential;
        PaymentAccountId = paymentAccountId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid LedgerId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public decimal Amount { get; private set; }

    public int DueDay { get; private set; }

    public BillFrequency Frequency { get; private set; }

    public string Category { get; private set; } = string.Empty;

    public bool IsEssential { get; private set; }

    public Guid PaymentAccountId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static Bill Create(
        Guid tenantId,
        Guid ledgerId,
        string name,
        decimal amount,
        int dueDay,
        BillFrequency frequency,
        string category,
        bool isEssential,
        Guid paymentAccountId)
    {
        var bill = new Bill(
            Guid.NewGuid(),
            tenantId,
            ledgerId,
            name,
            amount,
            dueDay,
            frequency,
            category,
            isEssential,
            paymentAccountId);

        bill.Raise(new BillCreatedDomainEvent(bill));

        return bill;
    }
}
