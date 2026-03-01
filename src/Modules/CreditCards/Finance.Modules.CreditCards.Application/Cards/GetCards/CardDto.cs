namespace Finance.Modules.CreditCards.Application.Cards.GetCards;

public sealed record CardDto(
    Guid Id,
    Guid LedgerId,
    string Name,
    int ClosingDay,
    int DueDay,
    Guid PaymentAccountId,
    decimal? CreditLimit,
    string? Color,
    string? Last4,
    string? Network,
    string CurrencyCode,
    Guid? BankId,
    DateTime CreatedAtUtc);
