using Finance.Modules.Cash.Application.Accounts.GetAccounts;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Cash.Infrastructure.Accounts;

internal sealed class AccountWithBalanceReader : IAccountWithBalanceReader
{
    private readonly CashDbContext _dbContext;

    public AccountWithBalanceReader(CashDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<AccountWithBalanceDto>> ReadAsync(
        Guid tenantId,
        Guid? ledgerId,
        bool includePockets,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Account> query = _dbContext.Accounts
            .AsNoTracking()
            .Where(a => a.TenantId == tenantId);

        if (ledgerId.HasValue)
        {
            query = query.Where(a => a.LedgerId == ledgerId.Value);
        }

        if (!includePockets)
        {
            query = query.Where(a => a.AccountType != AccountType.Pocket);
        }

        List<Account> accounts = await query.OrderBy(a => a.Name).ToListAsync(cancellationToken);
        if (accounts.Count == 0)
        {
            return [];
        }

        var accountIds = accounts.Select(a => a.Id).ToList();
        Dictionary<Guid, decimal> balances = await _dbContext.Transactions
            .Where(t => t.TenantId == tenantId && accountIds.Contains(t.AccountId))
            .GroupBy(t => t.AccountId)
            .Select(g => new { AccountId = g.Key, Balance = g.Sum(t => t.Amount) })
            .ToDictionaryAsync(x => x.AccountId, x => x.Balance, cancellationToken)
;

        var bankIds = accounts.Where(a => a.BankId.HasValue).Select(a => a.BankId!.Value).Distinct().ToList();
        Dictionary<Guid, string>? bankNames = null;
        if (bankIds.Count > 0)
        {
            bankNames = await _dbContext.Banks
                .Where(b => bankIds.Contains(b.Id))
                .ToDictionaryAsync(b => b.Id, b => b.Name, cancellationToken)
;
        }

        return accounts
            .Select(a => new AccountWithBalanceDto(
                a.Id,
                a.LedgerId,
                a.Name,
                a.AccountNumber,
                a.BankId,
                a.BankId.HasValue && bankNames != null ? bankNames.GetValueOrDefault(a.BankId.Value) : null,
                a.Agency,
                a.AccountType,
                balances.GetValueOrDefault(a.Id, 0m)))
            .ToList();
    }
}
