using Finance.Common.Application.Messaging;

namespace Finance.Modules.CreditCards.Application.Cards.UpdateCard;

public sealed record UpdateCardCommand(
    Guid CardId,
    string? Name = null,
    string? Color = null,
    string? Last4 = null,
    string? Network = null,
    string? CurrencyCode = null,
    Guid? BankId = null) : ICommand;
