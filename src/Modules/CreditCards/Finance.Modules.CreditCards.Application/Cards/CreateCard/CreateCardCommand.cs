using Finance.Common.Application.Messaging;

namespace Finance.Modules.CreditCards.Application.Cards.CreateCard;

public sealed record CreateCardCommand(
    Guid LedgerId,
    string Name,
    int ClosingDay,
    int DueDay,
    Guid PaymentAccountId,
    decimal? CreditLimit = null,
    string? Color = null,
    string? Last4 = null,
    string? Network = null,
    string CurrencyCode = "BRL",
    Guid? BankId = null) : ICommand<Guid>;
