using Finance.Modules.Ledgers.Domain.Accounts;

namespace Finance.Modules.Ledgers.Application.Accounts.CreateAccount;

public interface IAccountRepository
{
    Task AddAsync(Account account, CancellationToken cancellationToken = default);
    Task<Account?> FindByIdAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default);
    Task<int> CountByLedgerAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default);
    Task<Account?> GetFirstByLedgerAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default);
    Task<bool> IsReferencedAsPaymentAccountAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default);
    void Remove(Account account);
}
