using Finance.Common.Application.Validation;
using Finance.Modules.CreditCards.Application.Cards;

namespace Finance.Modules.CreditCards.Infrastructure.Validation;

internal sealed class CardExistenceValidator : ICardExistenceValidator
{
    private readonly ICardRepository _cardRepository;

    public CardExistenceValidator(ICardRepository cardRepository)
    {
        _cardRepository = cardRepository;
    }

    public async Task<bool> ExistsAsync(Guid tenantId, Guid cardId, CancellationToken cancellationToken = default)
    {
        return await _cardRepository.FindByIdAsync(tenantId, cardId, cancellationToken) is not null;
    }
}
