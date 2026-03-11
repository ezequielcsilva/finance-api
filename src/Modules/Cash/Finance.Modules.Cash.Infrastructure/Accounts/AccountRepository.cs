using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Cash.Infrastructure.Accounts;

internal sealed class AccountRepository : IAccountRepository
{
    private readonly CashDbContext _dbContext;

    public AccountRepository(CashDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Account account, CancellationToken cancellationToken = default)
    {
        await _dbContext.Accounts.AddAsync(account, cancellationToken);
    }

    public async Task<Account?> FindByIdAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Accounts
            .FirstOrDefaultAsync(a => a.TenantId == tenantId && a.Id == accountId, cancellationToken);
    }

    public async Task<Account?> FindByIdAndLedgerAsync(Guid tenantId, Guid ledgerId, Guid accountId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Accounts
            .FirstOrDefaultAsync(a => a.TenantId == tenantId && a.LedgerId == ledgerId && a.Id == accountId, cancellationToken);
    }

    public async Task<int> CountByLedgerAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Accounts
            .CountAsync(a => a.TenantId == tenantId && a.LedgerId == ledgerId, cancellationToken)
;
    }
}
