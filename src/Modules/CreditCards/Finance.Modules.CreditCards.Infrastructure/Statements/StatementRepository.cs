using Finance.Modules.CreditCards.Application.Statements;
using Finance.Modules.CreditCards.Domain.Statements;
using Finance.Modules.CreditCards.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.CreditCards.Infrastructure.Statements;

internal sealed class StatementRepository : IStatementRepository
{
    private readonly CreditCardsDbContext _dbContext;

    public StatementRepository(CreditCardsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Statement statement, CancellationToken cancellationToken = default)
    {
        await _dbContext.Statements.AddAsync(statement, cancellationToken);
    }

    public async Task<Statement?> FindByCardAndYearMonthAsync(Guid tenantId, Guid cardId, int year, int month, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Statements
            .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.CardId == cardId && s.Year == year && s.Month == month, cancellationToken)
;
    }

    public async Task<IReadOnlyList<Statement>> ListByCardAsync(Guid tenantId, Guid cardId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Statements
            .Where(s => s.TenantId == tenantId && s.CardId == cardId)
            .OrderByDescending(s => s.Year)
            .ThenByDescending(s => s.Month)
            .ToListAsync(cancellationToken)
;
    }

    public async Task<decimal> GetUsedBalanceByCardAsync(Guid tenantId, Guid cardId, CancellationToken cancellationToken = default)
    {
        decimal sum = await _dbContext.Statements
            .Where(s => s.TenantId == tenantId && s.CardId == cardId)
            .SumAsync(s => s.TotalCharges - s.TotalPayments, cancellationToken);

        return sum;
    }
}
