using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain.Accounts;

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
        string? bank,
        string? agency,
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
        Bank = bank;
        Agency = agency;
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

    public string? Bank { get; private set; }

    public string? Agency { get; private set; }

    public AccountType AccountType { get; private set; }

    public int? ClosingDay { get; private set; }

    public int? DueDay { get; private set; }

    public Guid? PaymentAccountId { get; private set; }

    public decimal? CreditLimit { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static Account Create(Guid tenantId, Guid ledgerId, string name, string accountNumber, string? bank = null, string? agency = null)
    {
        return new Account(
            Guid.NewGuid(),
            tenantId,
            ledgerId,
            name,
            accountNumber,
            bank,
            agency,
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
        decimal? creditLimit = null,
        string? bank = null,
        string? agency = null)
    {
        return new Account(
            Guid.NewGuid(),
            tenantId,
            ledgerId,
            name,
            accountNumber,
            bank,
            agency,
            AccountType.CreditCard,
            closingDay,
            dueDay,
            paymentAccountId,
            creditLimit);
    }

    public void Update(
        string? name = null,
        string? accountNumber = null,
        string? bank = null,
        string? agency = null,
        int? closingDay = null,
        int? dueDay = null,
        Guid? paymentAccountId = null,
        decimal? creditLimit = null)
    {
        if (name is not null)
        {
            Name = name;
        }

        if (accountNumber is not null)
        {
            AccountNumber = accountNumber;
        }

        if (bank is not null)
        {
            Bank = string.IsNullOrWhiteSpace(bank) ? null : bank;
        }

        if (agency is not null)
        {
            Agency = string.IsNullOrWhiteSpace(agency) ? null : agency;
        }

        if (closingDay.HasValue)
        {
            ClosingDay = closingDay;
        }

        if (dueDay.HasValue)
        {
            DueDay = dueDay;
        }

        if (paymentAccountId.HasValue)
        {
            PaymentAccountId = paymentAccountId;
        }

        if (creditLimit.HasValue)
        {
            CreditLimit = creditLimit;
        }
    }

    public void RaiseUpdated(Guid initiatorUserId)
    {
        Raise(new AccountUpdatedDomainEvent(this, initiatorUserId));
    }

    public void PrepareForDeletion(Guid initiatorUserId)
    {
        Raise(new AccountDeletedDomainEvent(this, initiatorUserId));
    }
}
