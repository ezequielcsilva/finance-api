using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.Bills;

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
        Guid paymentAccountId,
        Guid? initiatorUserId = null)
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

        bill.Raise(new BillCreatedDomainEvent(
            bill.TenantId,
            bill.Id,
            bill.LedgerId,
            bill.Amount,
            bill.DueDay,
            bill.Frequency.ToString(),
            initiatorUserId));

        return bill;
    }

    public void RaiseUpdated(Guid initiatorUserId)
    {
        Raise(new BillUpdatedDomainEvent(TenantId, Id, Amount, initiatorUserId));
    }

    public void Update(
        string? name = null,
        decimal? amount = null,
        int? dueDay = null,
        BillFrequency? frequency = null,
        string? category = null,
        bool? isEssential = null,
        Guid? paymentAccountId = null)
    {
        if (name is not null)
        {
            Name = name;
        }

        if (amount.HasValue)
        {
            Amount = amount.Value;
        }

        if (dueDay.HasValue)
        {
            DueDay = dueDay.Value;
        }

        if (frequency.HasValue)
        {
            Frequency = frequency.Value;
        }

        if (category is not null)
        {
            Category = category;
        }

        if (isEssential.HasValue)
        {
            IsEssential = isEssential.Value;
        }

        if (paymentAccountId.HasValue)
        {
            PaymentAccountId = paymentAccountId.Value;
        }
    }

    public void PrepareForDeletion(Guid initiatorUserId)
    {
        Raise(new BillDeletedDomainEvent(TenantId, Id, Amount, initiatorUserId));
    }
}
