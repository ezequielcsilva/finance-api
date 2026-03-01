using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.CreditCards.Application.Cards.GetCards;
using Finance.Modules.CreditCards.Domain.Cards;

namespace Finance.Modules.CreditCards.Application.Cards.GetCard;

public sealed class GetCardHandler : IQueryHandler<GetCardQuery, CardDto?>
{
    private readonly ICardRepository _cardRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetCardHandler(ICardRepository cardRepository, ICurrentTenant currentTenant)
    {
        _cardRepository = cardRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<CardDto?>> Handle(GetCardQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Card? card = await _cardRepository.FindByIdAsync(tenantId, request.CardId, cancellationToken);

        if (card is null)
        {
            return Result.Success<CardDto?>(null);
        }

        var dto = new CardDto(
            card.Id,
            card.LedgerId,
            card.Name,
            card.ClosingDay,
            card.DueDay,
            card.PaymentAccountId,
            card.CreditLimit,
            card.Color,
            card.Last4,
            card.Network,
            card.CurrencyCode,
            card.BankId,
            card.CreatedAtUtc);

        return Result.Success<CardDto?>(dto);
    }
}
