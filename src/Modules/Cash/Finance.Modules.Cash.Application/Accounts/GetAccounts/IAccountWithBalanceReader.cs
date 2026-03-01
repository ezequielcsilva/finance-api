namespace Finance.Modules.Cash.Application.Accounts.GetAccounts;

public interface IAccountWithBalanceReader
{
    Task<IReadOnlyList<AccountWithBalanceDto>> ReadAsync(
        Guid tenantId,
        Guid? ledgerId,
        bool includePockets,
        CancellationToken cancellationToken = default);
}
