using Finance.Modules.CreditCards.Application.Cards;
using Finance.Modules.CreditCards.Domain.Cards;
using Finance.Modules.CreditCards.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.CreditCards.Infrastructure.Cards;

internal sealed class CardRepository : ICardRepository
{
    private readonly CreditCardsDbContext _dbContext;

    public CardRepository(CreditCardsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Card card, CancellationToken cancellationToken = default)
    {
        await _dbContext.Cards.AddAsync(card, cancellationToken);
    }

    public async Task<Card?> FindByIdAsync(Guid tenantId, Guid cardId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Cards
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == cardId, cancellationToken);
    }

    public async Task<Card?> FindByIdAndLedgerAsync(Guid tenantId, Guid ledgerId, Guid cardId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Cards
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.LedgerId == ledgerId && c.Id == cardId, cancellationToken);
    }

    public async Task<IReadOnlyList<Card>> ListByLedgerAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default)
    {
        return await ListForTenantAsync(tenantId, ledgerId, cancellationToken);
    }

    public async Task<IReadOnlyList<Card>> ListForTenantAsync(Guid tenantId, Guid? ledgerId, CancellationToken cancellationToken = default)
    {
        IQueryable<Card> query = _dbContext.Cards.Where(c => c.TenantId == tenantId);

        if (ledgerId.HasValue)
        {
            query = query.Where(c => c.LedgerId == ledgerId.Value);
        }

        return await query
            .OrderBy(c => c.LedgerId)
            .ThenBy(c => c.Name)
            .ToListAsync(cancellationToken)
;
    }
}
