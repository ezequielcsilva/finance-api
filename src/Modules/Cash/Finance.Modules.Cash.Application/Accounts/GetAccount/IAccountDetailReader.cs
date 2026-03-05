namespace Finance.Modules.Cash.Application.Accounts.GetAccount;

public interface IAccountDetailReader
{
    Task<AccountDetailDto?> GetByIdAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default);
}
