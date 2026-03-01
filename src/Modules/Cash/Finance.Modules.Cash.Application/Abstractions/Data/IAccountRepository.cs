using Finance.Modules.Cash.Domain.Accounts;

namespace Finance.Modules.Cash.Application.Abstractions.Data;

public interface IAccountRepository
{
    Task AddAsync(Account account, CancellationToken cancellationToken = default);
    Task<Account?> FindByIdAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default);
    Task<int> CountByLedgerAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default);
}
