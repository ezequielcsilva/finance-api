using Finance.Common.Domain;

namespace Finance.Modules.CreditCards.Domain.Cards;

public sealed class Card : Entity, ITenantEntity
{
    private Card() { }

    public Card(
        Guid id,
        Guid tenantId,
        Guid ledgerId,
        string name,
        int closingDay,
        int dueDay,
        Guid paymentAccountId,
        decimal? creditLimit,
        string? color,
        string? last4,
        string? network,
        string currencyCode,
        Guid? bankId)
    {
        Id = id;
        TenantId = tenantId;
        LedgerId = ledgerId;
        Name = name;
        ClosingDay = closingDay;
        DueDay = dueDay;
        PaymentAccountId = paymentAccountId;
        CreditLimit = creditLimit;
        Color = color;
        Last4 = last4;
        Network = network;
        CurrencyCode = currencyCode;
        BankId = bankId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid LedgerId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int ClosingDay { get; private set; }
    public int DueDay { get; private set; }
    public Guid PaymentAccountId { get; private set; }
    public decimal? CreditLimit { get; private set; }
    public string? Color { get; private set; }
    public string? Last4 { get; private set; }
    public string? Network { get; private set; }
    public string CurrencyCode { get; private set; } = "BRL";
    public Guid? BankId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public void Update(string? name, string? color, string? last4, string? network, string? currencyCode, Guid? bankId)
    {
        if (name is not null) { Name = name; }
        if (color is not null) { Color = color; }
        if (last4 is not null) { Last4 = last4; }
        if (network is not null) { Network = network; }
        if (currencyCode is not null) { CurrencyCode = currencyCode; }
        if (bankId.HasValue) { BankId = bankId; }
    }
}
