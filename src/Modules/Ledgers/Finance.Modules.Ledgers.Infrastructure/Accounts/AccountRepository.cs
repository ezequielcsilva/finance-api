using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledgers.Infrastructure.Accounts;

internal sealed class AccountRepository : IAccountRepository
{
    private readonly LedgerDbContext _dbContext;

    public AccountRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Account account, CancellationToken cancellationToken = default)
    {
        await _dbContext.Accounts.AddAsync(account, cancellationToken).ConfigureAwait(false);
    }

    public async Task<Account?> FindByIdAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Accounts
            .FirstOrDefaultAsync(a => a.TenantId == tenantId && a.Id == accountId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<int> CountByLedgerAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Accounts
            .CountAsync(a => a.TenantId == tenantId && a.LedgerId == ledgerId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<Account?> GetFirstByLedgerAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Accounts
            .OrderBy(a => a.Name)
            .FirstOrDefaultAsync(a => a.TenantId == tenantId && a.LedgerId == ledgerId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<bool> IsReferencedAsPaymentAccountAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Accounts
            .AnyAsync(a => a.TenantId == tenantId && a.PaymentAccountId == accountId, cancellationToken)
            .ConfigureAwait(false);
    }

    public void Remove(Account account)
    {
        _dbContext.Accounts.Remove(account);
    }
}
