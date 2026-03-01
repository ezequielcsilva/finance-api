using Finance.Common.Domain;

namespace Finance.Modules.Cash.Domain.Accounts;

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
        Guid? bankId,
        string? agency,
        AccountType accountType,
        Guid? parentAccountId,
        string? color,
        string? icon,
        string currencyCode,
        bool isArchived)
    {
        Id = id;
        TenantId = tenantId;
        LedgerId = ledgerId;
        Name = name;
        AccountNumber = accountNumber;
        BankId = bankId;
        Agency = agency;
        AccountType = accountType;
        ParentAccountId = parentAccountId;
        Color = color;
        Icon = icon;
        CurrencyCode = currencyCode;
        IsArchived = isArchived;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid LedgerId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string AccountNumber { get; private set; } = string.Empty;

    public Guid? BankId { get; private set; }

    public string? Agency { get; private set; }

    public AccountType AccountType { get; private set; }

    /// <summary>For Pocket accounts: the funding account (Checking/Savings) that backs this pocket.</summary>
    public Guid? ParentAccountId { get; private set; }

    public string? Color { get; private set; }

    public string? Icon { get; private set; }

    public string CurrencyCode { get; private set; } = "BRL";

    public bool IsArchived { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static Account Create(
        Guid tenantId,
        Guid ledgerId,
        string name,
        string accountNumber,
        AccountType accountType,
        Guid? bankId = null,
        string? agency = null)
    {
        if (accountType == AccountType.Pocket)
        {
            throw new ArgumentException("Use CreatePocketAccount for Pocket accounts.", nameof(accountType));
        }

        return new Account(
            Guid.NewGuid(),
            tenantId,
            ledgerId,
            name,
            accountNumber,
            bankId,
            agency,
            accountType,
            null,
            null,
            null,
            "BRL",
            false);
    }

    /// <summary>Cria conta Pocket. Usado somente pelo módulo Pockets via ICreatePocketAccountService.</summary>
    public static Account CreatePocketAccount(
        Guid tenantId,
        Guid ledgerId,
        Guid fundingAccountId,
        string name)
    {
        if (fundingAccountId == Guid.Empty)
        {
            throw new ArgumentException("Funding account is required for Pocket.", nameof(fundingAccountId));
        }

        return new Account(
            Guid.NewGuid(),
            tenantId,
            ledgerId,
            name,
            "POCKET",
            null,
            null,
            AccountType.Pocket,
            fundingAccountId,
            null,
            null,
            "BRL",
            false);
    }

    public void Update(
        string? name = null,
        string? accountNumber = null,
        Guid? bankId = null,
        bool updateBank = false,
        string? agency = null,
        string? color = null,
        string? icon = null,
        string? currencyCode = null)
    {
        if (name is not null)
        {
            Name = name;
        }

        if (accountNumber is not null)
        {
            AccountNumber = accountNumber;
        }

        if (updateBank)
        {
            BankId = bankId;
        }

        if (agency is not null)
        {
            Agency = string.IsNullOrWhiteSpace(agency) ? null : agency;
        }

        if (color is not null)
        {
            Color = string.IsNullOrWhiteSpace(color) ? null : color.Trim();
        }

        if (icon is not null)
        {
            Icon = string.IsNullOrWhiteSpace(icon) ? null : icon.Trim();
        }

        if (currencyCode is not null)
        {
            CurrencyCode = currencyCode.Trim();
        }
    }

    public void Archive()
    {
        IsArchived = true;
    }
}
