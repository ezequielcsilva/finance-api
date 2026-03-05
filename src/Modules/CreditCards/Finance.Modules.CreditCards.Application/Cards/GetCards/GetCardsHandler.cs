using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.CreditCards.Application.Statements;
using Finance.Modules.CreditCards.Domain.Cards;

namespace Finance.Modules.CreditCards.Application.Cards.GetCards;

public sealed class GetCardsHandler : IQueryHandler<GetCardsQuery, IReadOnlyList<CardDto>>
{
    private readonly ICardRepository _cardRepository;
    private readonly IStatementRepository _statementRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetCardsHandler(ICardRepository cardRepository, IStatementRepository statementRepository, ICurrentTenant currentTenant)
    {
        _cardRepository = cardRepository;
        _statementRepository = statementRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<CardDto>>> Handle(GetCardsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<Card> cards = await _cardRepository.ListForTenantAsync(tenantId, request.LedgerId, cancellationToken);

        var dtos = new List<CardDto>();
        foreach (Card c in cards)
        {
            decimal usedBalance = await _statementRepository.GetUsedBalanceByCardAsync(tenantId, c.Id, cancellationToken);
            decimal? availableLimit = c.CreditLimit.HasValue ? c.CreditLimit.Value - usedBalance : null;
            dtos.Add(MapToDto(c, usedBalance, availableLimit));
        }

        return Result.Success<IReadOnlyList<CardDto>>(dtos);
    }

    private static CardDto MapToDto(Card c, decimal usedBalance, decimal? availableLimit) => new(
        c.Id,
        c.LedgerId,
        c.Name,
        c.ClosingDay,
        c.DueDay,
        c.CreditLimit,
        c.Color,
        c.Last4,
        c.Network,
        c.CurrencyCode,
        c.BankId,
        c.CreatedAtUtc,
        usedBalance,
        availableLimit);
}
