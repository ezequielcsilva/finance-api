using Finance.Modules.Cash.Infrastructure.Database;
using Finance.Modules.Pockets.Application.Pockets;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Cash.Infrastructure.Accounts;

internal sealed class AccountBalanceReader : IAccountBalanceReader
{
    private readonly CashDbContext _dbContext;

    public AccountBalanceReader(CashDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<decimal> GetBalanceAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default)
    {
        decimal? balance = await _dbContext.Transactions
            .Where(t => t.TenantId == tenantId && t.AccountId == accountId)
            .SumAsync(t => (decimal?)t.Amount, cancellationToken)
;

        return balance ?? 0;
    }
}
