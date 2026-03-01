using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.CreditCards.Domain.Cards;

namespace Finance.Modules.CreditCards.Application.Cards.GetCards;

public sealed class GetCardsHandler : IQueryHandler<GetCardsQuery, IReadOnlyList<CardDto>>
{
    private readonly ICardRepository _cardRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetCardsHandler(ICardRepository cardRepository, ICurrentTenant currentTenant)
    {
        _cardRepository = cardRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<CardDto>>> Handle(GetCardsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<Card> cards = await _cardRepository.ListForTenantAsync(tenantId, request.LedgerId, cancellationToken);

        var dtos = cards.Select(c => MapToDto(c)).ToList();

        return Result.Success<IReadOnlyList<CardDto>>(dtos);
    }

    private static CardDto MapToDto(Card c) => new(
        c.Id,
        c.LedgerId,
        c.Name,
        c.ClosingDay,
        c.DueDay,
        c.PaymentAccountId,
        c.CreditLimit,
        c.Color,
        c.Last4,
        c.Network,
        c.CurrencyCode,
        c.BankId,
        c.CreatedAtUtc);
}
