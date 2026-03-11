namespace Finance.Modules.Cash.Application.Accounts.GetAccount;

public interface IAccountDetailReader
{
    /// <summary>Gets account by tenant and id. Prefer overload with ledgerId for ledger-scoped operations.</summary>
    Task<AccountDetailDto?> GetByIdAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default);

    /// <summary>Gets account scoped by tenant and ledger. Returns null if account belongs to another ledger.</summary>
    Task<AccountDetailDto?> GetByIdAndLedgerAsync(Guid tenantId, Guid ledgerId, Guid accountId, CancellationToken cancellationToken = default);
}
