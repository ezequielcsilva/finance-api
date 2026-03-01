using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Banks;
using Finance.Modules.Cash.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Cash.Infrastructure.Banks;

internal sealed class BankRepository : IBankRepository
{
    private readonly CashDbContext _dbContext;

    public BankRepository(CashDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> ExistsAsync(Guid bankId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Banks.AnyAsync(b => b.Id == bankId && b.IsActive, cancellationToken);
    }

    public async Task<IReadOnlyList<Bank>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Banks
            .AsNoTracking()
            .Where(b => b.IsActive)
            .OrderBy(b => b.Code)
            .ToListAsync(cancellationToken)
;
    }
}
