using Finance.Modules.Cash.Domain.Accounts;

namespace Finance.Modules.Cash.Application.Abstractions.Data;

public interface IAccountRepository
{
    Task AddAsync(Account account, CancellationToken cancellationToken = default);

    /// <summary>Finds account by tenant and id. Prefer FindByIdAndLedgerAsync for ledger-scoped operations.</summary>
    Task<Account?> FindByIdAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default);

    /// <summary>Finds account scoped by tenant and ledger. Returns null if account belongs to another ledger.</summary>
    Task<Account?> FindByIdAndLedgerAsync(Guid tenantId, Guid ledgerId, Guid accountId, CancellationToken cancellationToken = default);

    Task<int> CountByLedgerAsync(Guid tenantId, Guid ledgerId, CancellationToken cancellationToken = default);
}
