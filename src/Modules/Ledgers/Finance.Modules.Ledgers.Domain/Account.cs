using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain;

public sealed class Account : Entity, ITenantEntity
{
    private Account()
    {
    }

    private Account(
        Guid id,
        Guid tenantId,
        Guid ledgerId,
        string name,
        string accountNumber,
        AccountType accountType,
        int? closingDay,
        int? dueDay,
        Guid? paymentAccountId,
        decimal? creditLimit)
    {
        Id = id;
        TenantId = tenantId;
        LedgerId = ledgerId;
        Name = name;
        AccountNumber = accountNumber;
        AccountType = accountType;
        ClosingDay = closingDay;
        DueDay = dueDay;
        PaymentAccountId = paymentAccountId;
        CreditLimit = creditLimit;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid LedgerId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string AccountNumber { get; private set; } = string.Empty;

    public AccountType AccountType { get; private set; }

    public int? ClosingDay { get; private set; }

    public int? DueDay { get; private set; }

    public Guid? PaymentAccountId { get; private set; }

    public decimal? CreditLimit { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static Account Create(Guid tenantId, Guid ledgerId, string name, string accountNumber)
    {
        return new Account(
            Guid.NewGuid(),
            tenantId,
            ledgerId,
            name,
            accountNumber,
            AccountType.Checking,
            null,
            null,
            null,
            null);
    }

    public static Account CreateCreditCard(
        Guid tenantId,
        Guid ledgerId,
        string name,
        string accountNumber,
        int closingDay,
        int dueDay,
        Guid paymentAccountId,
        decimal? creditLimit = null)
    {
        return new Account(
            Guid.NewGuid(),
            tenantId,
            ledgerId,
            name,
            accountNumber,
            AccountType.CreditCard,
            closingDay,
            dueDay,
            paymentAccountId,
            creditLimit);
    }
}
