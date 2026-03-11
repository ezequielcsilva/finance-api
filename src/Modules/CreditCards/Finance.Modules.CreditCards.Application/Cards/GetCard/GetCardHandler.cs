using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.CreditCards.Application.Cards.GetCards;
using Finance.Modules.CreditCards.Application.Statements;
using Finance.Modules.CreditCards.Domain.Cards;

namespace Finance.Modules.CreditCards.Application.Cards.GetCard;

public sealed class GetCardHandler(
    ICardRepository cardRepository,
    IStatementRepository statementRepository,
    ICurrentTenant currentTenant,
    ICurrentLedger currentLedger) : IQueryHandler<GetCardQuery, CardDto?>
{
    public async Task<Result<CardDto?>> Handle(GetCardQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        Guid ledgerId = currentLedger.GetRequiredLedgerId();

        Card? card = await cardRepository.FindByIdAndLedgerAsync(tenantId, ledgerId, request.CardId, cancellationToken);

        if (card is null)
        {
            return Result.Success<CardDto?>(null);
        }

        decimal usedBalance = await statementRepository.GetUsedBalanceByCardAsync(tenantId, card.Id, cancellationToken);
        decimal? availableLimit = card.CreditLimit.HasValue ? card.CreditLimit.Value - usedBalance : null;

        var dto = new CardDto(
            card.Id,
            card.LedgerId,
            card.Name,
            card.ClosingDay,
            card.DueDay,
            card.CreditLimit,
            card.Color,
            card.Last4,
            card.Network,
            card.CurrencyCode,
            card.BankId,
            card.CreatedAtUtc,
            usedBalance,
            availableLimit);

        return Result.Success<CardDto?>(dto);
    }
}
