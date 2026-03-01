using Finance.Common.Application.Messaging;
using Finance.Modules.CreditCards.Application.Cards.GetCards;

namespace Finance.Modules.CreditCards.Application.Cards.GetCard;

public sealed record GetCardQuery(Guid CardId) : IQuery<CardDto?>;
