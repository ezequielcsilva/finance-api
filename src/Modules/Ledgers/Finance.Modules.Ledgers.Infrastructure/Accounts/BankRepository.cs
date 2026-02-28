using Finance.Modules.Ledgers.Application.Banks;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.Accounts;

internal sealed class BankRepository : IBankRepository
{
    private readonly LedgerDbContext _dbContext;

    public BankRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> ExistsAsync(Guid bankId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Banks.AnyAsync(b => b.Id == bankId && b.IsActive, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<Bank>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Banks
            .AsNoTracking()
            .Where(b => b.IsActive)
            .OrderBy(b => b.Code)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
