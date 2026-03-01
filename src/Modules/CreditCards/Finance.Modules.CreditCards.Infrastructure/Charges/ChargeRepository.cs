using Finance.Modules.CreditCards.Application.Charges;
using Finance.Modules.CreditCards.Domain.Charges;
using Finance.Modules.CreditCards.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.CreditCards.Infrastructure.Charges;

internal sealed class ChargeRepository : IChargeRepository
{
    private readonly CreditCardsDbContext _dbContext;

    public ChargeRepository(CreditCardsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> ExistsAsync(Guid tenantId, Guid chargeId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Charges
            .AnyAsync(c => c.TenantId == tenantId && c.Id == chargeId, cancellationToken)
;
    }

    public async Task AddAsync(Charge charge, CancellationToken cancellationToken = default)
    {
        await _dbContext.Charges.AddAsync(charge, cancellationToken);
    }

    public async Task<IReadOnlyList<Charge>> ListByStatementIdAsync(Guid tenantId, Guid statementId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Charges
            .Where(c => c.TenantId == tenantId && c.StatementId == statementId)
            .OrderBy(c => c.OccurredAtUtc)
            .ToListAsync(cancellationToken)
;
    }
}
