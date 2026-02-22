namespace Finance.Modules.Ledgers.Application.Accounts.GetAccounts;

public interface IAccountWithBalanceReader
{
    Task<IReadOnlyList<AccountWithBalanceDto>> ReadAsync(
        Guid tenantId,
        Guid? ledgerId,
        CancellationToken cancellationToken = default);
}
