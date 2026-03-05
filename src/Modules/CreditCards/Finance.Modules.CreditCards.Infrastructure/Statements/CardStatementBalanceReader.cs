using Finance.Modules.CreditCards.Domain.Cards;
using Finance.Modules.CreditCards.Domain.Statements;
using Finance.Modules.CreditCards.Infrastructure.Database;
using Finance.Modules.CreditCards.IntegrationEvents;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.CreditCards.Infrastructure.Statements;

internal sealed class CardStatementBalanceReader(CreditCardsDbContext dbContext) : ICardStatementBalanceReader
{
    public async Task<IReadOnlyList<CardStatementBalanceDto>> GetByDueDateRangeAsync(
        Guid tenantId,
        Guid? creditCardId,
        DateOnly from,
        DateOnly to,
        Guid? ledgerId = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Statement> query = dbContext.Statements
            .Where(s => s.TenantId == tenantId
                && s.DueDate >= from
                && s.DueDate <= to);

        if (creditCardId.HasValue && creditCardId.Value != Guid.Empty)
        {
            query = query.Where(s => s.CardId == creditCardId.Value);
        }

        var joined = query
            .Join(
                dbContext.Cards,
                s => s.CardId,
                c => c.Id,
                (s, c) => new { Statement = s, Card = c });

        if (ledgerId.HasValue && ledgerId.Value != Guid.Empty)
        {
            joined = joined.Where(x => x.Card.LedgerId == ledgerId.Value);
        }

        List<CardStatementBalanceDto> result = await joined
            .Select(x => new CardStatementBalanceDto(
                x.Statement.CardId,
                x.Card.Name,
                x.Statement.DueDate,
                x.Statement.TotalCharges - x.Statement.TotalPayments))
            .ToListAsync(cancellationToken);

        return result;
    }
}
