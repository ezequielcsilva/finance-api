using Finance.Modules.Cash.Application.Accounts.GetAccount;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Cash.Infrastructure.Accounts;

internal sealed class AccountDetailReader : IAccountDetailReader
{
    private readonly CashDbContext _dbContext;

    public AccountDetailReader(CashDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AccountDetailDto?> GetByIdAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default)
    {
        return await GetByIdCoreAsync(tenantId, null, accountId, cancellationToken);
    }

    public async Task<AccountDetailDto?> GetByIdAndLedgerAsync(Guid tenantId, Guid ledgerId, Guid accountId, CancellationToken cancellationToken = default)
    {
        return await GetByIdCoreAsync(tenantId, ledgerId, accountId, cancellationToken);
    }

    private async Task<AccountDetailDto?> GetByIdCoreAsync(Guid tenantId, Guid? ledgerId, Guid accountId, CancellationToken cancellationToken)
    {
        IQueryable<Account> query = _dbContext.Accounts
            .AsNoTracking()
            .Where(a => a.TenantId == tenantId && a.Id == accountId);

        if (ledgerId.HasValue)
        {
            query = query.Where(a => a.LedgerId == ledgerId.Value);
        }

        Account? account = await query.FirstOrDefaultAsync(cancellationToken);
        if (account is null)
        {
            return null;
        }

        decimal balance = await _dbContext.Transactions
            .Where(t => t.TenantId == tenantId && t.AccountId == accountId)
            .SumAsync(t => (decimal?)t.Amount, cancellationToken) ?? 0m;

        string? bankName = null;
        if (account.BankId.HasValue)
        {
            bankName = await _dbContext.Banks
                .Where(b => b.Id == account.BankId.Value)
                .Select(b => b.Name)
                .FirstOrDefaultAsync(cancellationToken);
        }

        return new AccountDetailDto(
            account.Id,
            account.LedgerId,
            account.Name,
            account.AccountNumber,
            account.BankId,
            bankName,
            account.Agency,
            account.AccountType,
            balance,
            account.Color,
            account.Icon,
            account.CurrencyCode,
            account.IsArchived,
            account.CreatedAtUtc);
    }
}
