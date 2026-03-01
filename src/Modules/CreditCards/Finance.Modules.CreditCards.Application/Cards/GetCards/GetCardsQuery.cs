using Finance.Common.Application.Messaging;

namespace Finance.Modules.CreditCards.Application.Cards.GetCards;

public sealed record GetCardsQuery(Guid? LedgerId = null) : IQuery<IReadOnlyList<CardDto>>;
