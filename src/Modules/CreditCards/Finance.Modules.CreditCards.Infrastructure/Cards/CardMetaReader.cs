using Finance.Modules.CreditCards.Domain.Cards;
using Finance.Modules.CreditCards.Infrastructure.Database;
using Finance.Modules.CreditCards.IntegrationEvents;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.CreditCards.Infrastructure.Cards;

internal sealed class CardMetaReader(CreditCardsDbContext dbContext) : ICardMetaReader
{
    public async Task<IReadOnlyList<CardMetaDto>> GetByTenantAsync(
        Guid tenantId,
        Guid? creditCardId,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Card> query = dbContext.Cards.Where(c => c.TenantId == tenantId);

        if (creditCardId.HasValue && creditCardId.Value != Guid.Empty)
        {
            query = query.Where(c => c.Id == creditCardId.Value);
        }

        return await query
            .Select(c => new CardMetaDto(c.Id, c.Name, c.ClosingDay, c.DueDay))
            .ToListAsync(cancellationToken);
    }
}
