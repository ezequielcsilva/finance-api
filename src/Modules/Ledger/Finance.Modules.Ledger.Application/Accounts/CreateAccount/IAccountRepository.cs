using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.Accounts.CreateAccount;

public interface IAccountRepository
{
    Task AddAsync(Account account, CancellationToken cancellationToken = default);
}
